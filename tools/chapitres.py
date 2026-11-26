import json,sys
def E(**k):
    d=dict(foyer=0,usure=0,exposition=0,casier=0,pression=0,dettePerso=0,argent=0,capacite=0,ouvrirZone=False); d.update(k); return d
def S(t,si="",**k): return dict(texte=t,si=si,effets=E(**k))
def O(type,cible,libelle,seuil=0): return dict(type=type,cible=cible,seuil=seuil,libelle=libelle)
def Opt(lib,t,drap,livre=False,**k): return dict(libelle=lib,texte=t,drapeau=drap,livre=livre,effets=E(**k))
def D(id,q,opts): return dict(id=id,question=q,options=opts)
NOD=dict(id="",question="",options=[])
C=[]
def ch(id,num,titre,partie,lieu,age,sem,ouv,obj,clo,rec,dec=None,ill=None):
    C.append(dict(id=id,numero=num,titre=titre,partie=partie,lieu=lieu,illustration=ill or id,ageMin=age,semainesMin=sem,
                  ouverture=ouv,decision=dec or NOD,objectifs=obj,cloture=clo,recompense=rec))

ch("c00",0,"Le Vide","Prologue","Belle de Mai",18,0,[
 S("L'année de tes dix-sept ans. Le bus ne passe jamais à l'heure, mais il passe. Ta mère part avant six heures. Sur la table, un mot : « Pain. Ne traîne pas. »"),
 S("Au printemps, Serge Lanza, l'associé du Vieux Lucien, n'est pas rentré un jeudi. Au commissariat, on a dit à sa femme : « Il est majeur, madame. » Elle a laissé la lumière du palier allumée trois nuits."),
 S("Fin juin, le même jour : ta mère fait un malaise au travail, le dossier de Mme Aubanel doit être rendu, et Lucien te fait demander depuis l'hôpital. Tu as choisi ta mère. Le dossier a expiré. Lucien est mort dans la nuit, après t'avoir fait demander deux fois."),
],[],[],E())

ch("c01",1,"Les comptes qui restent","Avant la campagne","Saint-Pierre · la Joliette",18,3,[
 S("Saint-Pierre. Castellan tient le cordon. Des hommes que personne ne salue. Une gerbe signée « A. ». Un homme en costume clair serre la main de Madeleine et te regarde : « On se verra quand vous serez majeur. »"),
 S("Tes dix-huit ans. Madeleine Pagès te remet la clé d'un box à Saint-Mauront, comme Lucien l'avait demandé. Dedans : un carnet, une enveloppe scellée, une photo de ta mère jeune."),
 S("Sab lit le carnet dans la cuisine de la Joliette. « Ça, c'est pas de la compta. C'est des promesses. » Un « S. » à chaque page jusqu'en avril, puis plus rien. Un « V. » dans les marges. Une ligne rayée et réécrite : « pour le petit », à côté d'un prénom, Vincent."),
],[O("Knowledge",3,"Comprendre le carnet : connaître 3 quartiers",2)],[
 S("Ta mère demande ce que tu faisais à la Joliette. Tu dis « rien ». C'est ton premier mensonge.",foyer=-2),
 S("Le soir, un numéro inconnu sur le Fil : « Bon anniversaire. On parlera de Serge en janvier. »"),
],E(argent=500))

ch("c02",2,"Le représentant","Avant la campagne","Une brasserie de la Joliette",18,4,[
 S("Walid est revenu. Maigri. Il reprend le canapé et ne dit pas où il était."),
 S("La veille du rendez-vous, Walid rentre l'arcade ouverte. Il ne dit pas pourquoi. Tu comprends que c'est pour toi.",exposition=5),
 S("Midi, à l'heure des employés de bureau. Le Notaire a déjà payé les cafés. Il dit « nous », jamais « je ». Il réclame tout de suite une partie des avances : l'argent de Serge a nourri des affaires qui n'ont rien rendu. Il glisse qu'il connaît les horaires de ta mère. Tes genoux tremblent sous la table."),
],[O("OpenCharbons",2,"Tenir deux charbons"),O("Operators",3,"Garder trois opérateurs")],[
 S("Roger Mazet, docker retraité, ancien compagnon de Lucien, t'attend en bas de l'immeuble. Il connaît les financeurs. Il peut obtenir du temps, si tu reprends ce que tenait Serge, pour que personne ne se serve sur ta famille."),
 S("Ta mère : « Je t'en demande pas beaucoup. Juste de rentrer. » Walid : « Pas toi. » Tu as dit oui.",foyer=-5),
 S("Le lendemain matin, sur la table, le mot dit seulement : « Pain. »"),
],E(capacite=1),
 D("d1-notaire","Le Notaire attend ta réponse. Les avances, maintenant.",[
  Opt("Refuser","Tu refuses de payer avant de savoir qui a touché. Le Notaire sourit, se lève, laisse un pourboire. Trois jours plus tard, un monsieur bien habillé demande à Madame Zohra si le petit d'en face va bien.","refus-notaire",True,exposition=8,foyer=-3),
  Opt("Payer une partie","Tu poses ce que tu as. Le Notaire compte sans regarder. « C'est un début. » Tu viens d'apprendre deux choses : la dette se paie, et elle ne s'arrête jamais.","paye-notaire",False,argent=-2500,pression=-5),
 ]))

ch("c03",3,"L'homme qui connaissait Lucien","Acte II · Les rois du béton","Les Goudes, hors saison",19,6,[
 S("Un numéro inconnu. Un vieux pêcheur, Jean-Mi Roustan, ancien voisin de Lucien. Rendez-vous aux Goudes, sous la pluie, dans un restaurant aux chaises retournées."),
 S("Il sort des photos d'une pochette de pharmacie. Un homme jeune avec quatre autres. « C'est ton père. Vincent Rouvier. Tu lui ressembles. » Lucien avait compris trop tard ce qui se préparait.",foyer=-3),
],[O("Treasury",8000,"Une caisse de 8 000 €"),O("SecuredQuarters",1,"Verrouiller ta base")],[
 S("Tu poses la photo devant ta mère. Elle la retourne contre la table : « Pas maintenant. » Elle t'a menti sur ton père. Tu ne lui parles pas pendant une semaine.",foyer=-3),
],E(ouvrirZone=True))

ch("c04",4,"Les deux Marseille","Acte II · Les rois du béton","Saint-Mauront · Saint-Julien",20,6,[
 S("Kader, dit Tampon, a disparu. Il était trois fois dans le carnet, à côté du nom de Serge. La Compagnie et Tramontane s'accusent.",pression=3),
 S("Un garçon de dix-neuf ans meurt sur un parking. Marche blanche, son visage peint sur un mur. À la radio du quartier, sa mère demande qu'on arrête de dire « connu des services »."),
 S("Tigran Hovsepian te convoque dans l'arrière-salle du vieux café de Saint-Julien où la Compagnie est née. Il veut voir « celui qui ramasse les restes de Lucien ». Ta seule monnaie, c'est le carnet : tu sais qui doit quoi, y compris chez lui. Tu ne choisis aucun camp."),
],[O("Territory",10,"Tenir 10 % de la ville"),O("OpenCharbons",4,"Tenir quatre charbons")],[
 S("Walid est interpellé lors d'une descente et placé en détention aux Baumettes. Ta mère prépare le sac de linge. Son avocat, le Velours, est payé par « des amis ».",foyer=-5,exposition=5),
],E(argent=3000))

ch("c05",5,"Le premier royaume","Acte II · Les rois du béton","Belle de Mai",21,6,[
 S("Ilyès Camara, vingt et un ans, ton ami d'enfance, est tué. Prière à la mosquée, puis le corbillard part vers l'aéroport. Il n'aura pas de tombe ici. Rachid aux plus jeunes : « Ceux dont vous voulez la place, ils vont bien. »",foyer=-3,usure=5),
 S("Sur le Fil, une photo floue de toi et le mot « balance ». Deux heures après, ta mère a la capture. Tigran se porte garant de toi devant tout le monde. Maintenant, tu lui dois quelque chose.",exposition=5),
 S("Nabil, le grand frère d'Ilyès, t'attend dans la cage d'escalier. Il veut un nom. Il veut y aller ce soir."),
],[O("Operators",4,"Quatre opérateurs"),O("QuartersHeld",4,"Tenir 4 quartiers (contrôle 50 %)",50)],[
 S("« V. », c'est le Velours, l'ancien avocat de Lucien. Sa société immobilière a reçu des biens qui n'auraient jamais dû lui revenir."),
 S("Sab te rejoint. Rachid ne te serre plus la main."),
],E(capacite=1),
 D("d2-nabil","Nabil veut venger son frère cette nuit.",[
  Opt("Le retenir","Tu le tiens contre le mur jusqu'à ce qu'il pleure. Il ne fera rien cette nuit. Il ne te le pardonnera jamais.","nabil-retenu",True,pression=-3),
  Opt("Le laisser faire","Tu ne dis rien. Deux nuits plus tard, un garçon de Tramontane est blessé. Nabil est interpellé le surlendemain. Sa mère n'a plus un seul fils dehors.","nabil-venge",False,pression=10,exposition=5,casier=3),
 ]))

ch("c06",6,"Les quatre hommes","Acte II · Les rois du béton","Saint-Mauront · La Rose",23,8,[
 S("Quatre noms derrière l'accident de ton père : Castellan, qui tenait le cordon ; Mercadal, qui démolit et construit ; le Ruban, qui signe ; Esposito, qui a remorqué la voiture."),
 S("Madeleine te demande ce que tu sais sur la dette de son mari. Tu mens."),
],[O("Knowledge",10,"Remonter les noms : connaître 10 quartiers",2),O("Treasury",15000,"Une caisse de 15 000 €")],[
 S("La Rose, canicule, l'ascenseur en panne. Esposito, sous bracelet dans un studio, ment, se protège, puis parle par morceaux : l'accident de ton père n'en était pas un."),
 S("Esposito est mort. « Le cœur », dit-on. Personne n'y croit. L'aumônier Hadj Ismaël, qui le visitait en détention, te remet une enveloppe à ton nom."),
 S("Parloir aux Baumettes. Walid a maigri. Ta mère a mis ses habits du dimanche.",si="!flag:nabil-venge"),
 S("Parloir aux Baumettes. Walid a maigri. Dans la file, la mère de Nabil fait semblant de ne pas te voir.",si="flag:nabil-venge"),
],E(ouvrirZone=True))

ch("c07",7,"Le sang sur les façades","Acte II · Les rois du béton","Saint-Marcel · hôpital Nord",25,4,[
 S("Semaine noire. Un ministre parle de « reconquête » ; des renforts, des dizaines d'interpellations. Dix jours plus tard, la boulangère voit les mêmes allées et venues au même coin.",pression=5),
],[O("Territory",18,"Tenir 18 % de la ville"),O("SecuredQuarters",3,"Verrouiller trois quartiers")],[
 S("Nabil est passé chez Tramontane. « J'ai déjà enterré un frère pour toi. Ma mère en a plus qu'un. » C'est sa parole qui a donné le garage de Gaëtan.",si="flag:nabil-retenu"),
 S("Nabil est aux Baumettes. C'est un cousin à qui tu avais refusé une place qui a donné le garage de Gaëtan.",si="!flag:nabil-retenu"),
 S("Saint-Marcel. Toine, qui travaille au garage, était à côté de toi. Urgences de l'hôpital Nord, la nuit. La police prend toutes les identités, la tienne aussi. Sa mère ne te parle pas. Trois jours plus tard, elle te demande si tu as mangé.",foyer=-8,usure=8,exposition=5),
],E(argent=4000))

ch("c08",8,"Le prix de la vérité","Acte II · Les rois du béton","L'Évêché · le palais de justice",25,4,[
 S("Avec l'enveloppe d'Esposito, tu pièges Castellan. Il lâche un nom : Mercadal."),
 S("Madeleine te remet une lettre de Lucien trouvée dans ses papiers. Il croyait te protéger de ce monde. Il n'a fait que retarder le moment où ce monde viendrait te chercher. Le soir même, ta mère avoue."),
 S("Maître Benhamou, sans lever les yeux du dossier : « Vous avez jusqu'à vingt-huit ans pour faire reconnaître votre père. Pas d'analyse possible sur un mort. »"),
 S("Six heures du matin. Quatre jours de garde à vue à l'Évêché : banc en béton, ni lacets ni ceinture. Dans le couloir, le Velours t'attend et te tend sa carte."),
],[O("Treasury",20000,"Payer la procédure : 20 000 €"),O("Operators",5,"Cinq opérateurs")],[
 S("Le Ruban est mis en examen après un article dans Le Fanal. Prisca Ndoye, enquêtrice financière, a ton nom sur son bureau."),
],E(),
 D("d3-avocat","Qui te défend ?",[
  Opt("Maître Benhamou","Tu laisses la carte du Velours sur la table. Benhamou arrive le deuxième jour. Tu ressors sous contrôle judiciaire, et tu ne dois rien à personne.","benhamou",True,casier=5,dettePerso=3000),
  Opt("Le Velours","Tu prends la carte. Tu sors le soir même. Dans la voiture, le Velours dit seulement : « Nos amis sont contents. » Tu viens de changer de propriétaire.","velours",False,casier=1,pression=-5),
 ]))

ch("c09",9,"La chambre 214","Partie IV · Le trône de Marseille","Centre de rééducation · Belle de Mai",26,10,[
 S("La mère de Toine appelle, pas l'hôpital : tu n'es pas de la famille. Il s'est réveillé. Paralysé d'un côté, il parle lentement : « Qu'est-ce que t'as fait ? » « J'ai essayé de comprendre. Maintenant je suis dedans. »"),
 S("Lina Bouzid, l'orthophoniste, lui réapprend le mot « mer ». Tu reviens chaque semaine. Pour lui, puis pour elle."),
 S("Ta mère est fatiguée, les jambes enflées. Elle continue les ménages."),
],[O("ActiveFluxes",1,"Ouvrir un premier flux"),O("Territory",25,"Tenir un quart de la ville")],[
 S("Les reins. Ta mère refuse l'appartement du 8e : « Mes morts sont ici, mon coiffeur est ici. » Pour la dialyse, elle prend le véhicule sanitaire avec « ses collègues », pas ton taxi.",foyer=-5),
 S("Le tribunal reconnaît Vincent Rouvier comme ton père. Castellan est mort avant son procès.",si="flag:benhamou"),
 S("L'audience est renvoyée deux fois : le Velours a d'autres priorités. Le tribunal finit quand même par reconnaître Vincent Rouvier comme ton père. Castellan est mort avant son procès.",si="!flag:benhamou"),
 S("Walid est sorti. Il ne parle pas de dedans. Toine est revenu au garage tenir un tournevis."),
 S("Sab, chez Madeleine : la dette a grossi. Elle est faite pour ne jamais s'éteindre.",si="!flag:paye-notaire"),
 S("Sab, chez Madeleine : la dette a grossi plus vite que les autres. Tu as montré que tu paies.",si="flag:paye-notaire",dettePerso=2000),
 S("Prisca Ndoye : « Votre voiture, c'est un leasing ? Au nom de qui ? »",pression=3),
],E(capacite=1))

ch("c10",10,"La grande réunion","Partie IV · Le trône de Marseille","Un mariage à l'Estaque",30,8,[
 S("Le mariage de la nièce de Rosalie, à l'Estaque. En marge de la fête, une dizaine de personnes veulent arrêter une guerre qui coûte trop cher. Tu leur dis que ce sont les petits et les familles qui paient."),
 S("Sab pose une feuille sur la nappe : le même argent a financé la Compagnie et Tramontane depuis le début."),
 S("Le Fil sonne. Une voix que personne n'a jamais vue : « Je ne vends rien. Je loue le temps des autres. » Rosalie te regarde : « Tu es déjà des nôtres. »"),
],[O("Territory",35,"Tenir 35 % de la ville"),O("SecuredQuarters",6,"Verrouiller six quartiers")],[
 S("Tonio Ferrara est mort. Les semaines de vengeance commencent.",usure=5),
 S("Vespa, un des anciens de Tramontane, est arrêté au petit matin et transféré loin de Marseille. On dit que c'est toi qui l'as donné. Tu ne démens pas.",exposition=5),
 S("Ta mère rechute.",foyer=-5),
],E(argent=8000))

ch("c11",11,"Le dernier héritage","Partie IV · Le trône de Marseille","Un parking · la cour d'Aix · Saint-Mauront",33,8,[
 S("Un parking de Mercadal, sous une caméra. Les deux le savent ; personne ne lève la main. Il reconnaît une partie : Lucien a essayé de sauver ton père, il est arrivé trop tard. Puis : « Tu es devenu nous. »"),
],[O("Treasury",40000,"Une caisse de 40 000 €"),O("Territory",40,"Tenir 40 % de la ville")],[
 S("Cour d'Aix : l'arrêt est lu en trois minutes, après des années. Les biens revendus sont perdus, une partie est gelée par l'enquête. Au pénal, la mort de ton père est prescrite. Tu récupères ce qui reste.",si="flag:benhamou",argent=30000),
 S("Cour d'Aix : l'arrêt est lu en trois minutes. Les biens revendus sont perdus, une partie est gelée, et le Velours a pris sa part. Au pénal, la mort de ton père est prescrite.",si="!flag:benhamou",argent=10000),
 S("Dans la maison de la famille vit encore Mme Ferrand, quatre-vingt-quatre ans, sous un très vieux bail. Elle te sert un café : « Votre père s'asseyait là. » Tu ne l'expulses pas."),
 S("Tu dis enfin la vérité à Madeleine. Elle ne pleure pas. Elle dit : « Merci de ne plus mentir. »",foyer=3),
],E())

ch("c12",12,"Une seule ville","Partie V · Le patron de Marseille","Saint-Pierre",35,8,[
 S("L'enquête de Prisca aboutit. Sab prend la peine. Elle se tait."),
 S("Ta mère est morte pendant que tu étais dedans. Quarante minutes sous escorte à Saint-Pierre ; l'escorte reste au fond de l'église. Walid tient le cordon. Madame Zohra te touche la main. Une gerbe signée « A. ».",si="detenu",foyer=-15,usure=10),
 S("Ta mère est morte. Toute la rue est venue, pour elle. Walid tient le cordon. Madame Zohra te touche la main ; personne d'autre n'ose. Le prêtre dit son prénom, jamais le tien. Une gerbe signée « A. ».",si="libre",foyer=-15,usure=10),
],[O("Territory",50,"Tenir la moitié de la ville")],[
 S("On t'appelle désormais pour qu'une guerre s'arrête. Un jeune te dit qu'il veut réussir comme toi. Tu lui fais la liste de ceux qui t'ont accompagné."),
],E(argent=10000))

ch("c13",13,"Le dernier royaume","Partie V · Le patron de Marseille","Un bureau sans enseigne, la Joliette",37,6,[
 S("L'Armateur est tombé à l'étranger : avoirs gelés, trente secondes à la radio entre la météo et l'OM. Ses locataires cherchent un propriétaire."),
 S("Le Notaire pose une clé sur la table, celle de son bureau de la Joliette. « Maintenant, c'est vous qu'on rembourse. »"),
],[],[
 S("Toine est mort seul chez lui, une crise dans la nuit, douze ans après la balle. Lina l'a trouvé. Le dossier est rouvert, tu es réentendu.",foyer=-10,casier=3),
 S("Lina est partie.",si="couple"),
 S("Ton dossier part à Paris, au parquet national."),
],E(),
 D("d4-cle","La clé du Notaire est sur la table.",[
  Opt("Prendre la clé","Tu prends la clé. Le bureau sent le tabac froid. Tu ne tiens aucune rue : la Compagnie et Tramontane te doivent de l'argent. Tu loues le temps des autres.","cle",True,argent=20000,pression=10,foyer=-5),
  Opt("Laisser la clé","Tu laisses la clé sur la table. Le Notaire la reprend sans un mot. Quelqu'un d'autre louera le temps des autres. Toi, tu rentres à pied.","sans-cle",False,pression=-10,foyer=10),
 ]))

ch("c14",14,"Marseille n'oublie pas","Épilogue","Saint-Pierre · Belle de Mai",38,0,[
 S("Toussaint à Saint-Pierre. Toine d'abord, puis Lucien. Tu passes devant la tombe de ta mère sans t'arrêter, puis tu reviens. Madeleine t'attendait. Elle te rend la photo de ton père."),
 S("Un garçon de vingt-deux ans veut savoir comment on devient toi. « Le pouvoir, c'est pas seulement faire baisser les yeux aux autres. C'est aussi plus pouvoir regarder les tiens dans les yeux. » Il ne comprend pas encore."),
 S("Soir de match. Le Vélodrome au loin, le bus de nuit, la Bonne Mère allumée. Sur ton bureau, une convocation. Le Fil vibre : un message de Vespa, depuis sa cellule. Rien ne s'arrête.",si="flag:cle"),
 S("Soir de match. Le Vélodrome au loin, le bus de nuit, la Bonne Mère allumée. Tu n'as pas de bureau. Le Fil vibre quand même. Rien ne s'arrête.",si="!flag:cle"),
 S("Marseille ne dort jamais. Marseille n'oublie jamais. Et désormais, Marseille connaît ton nom.",si="flag:cle"),
 S("On voulait tous sortir du quartier. Finalement, c'est le quartier qui nous a jamais quittés."),
],[],[],E())

ids=[c["id"] for c in C]; assert len(set(ids))==len(ids)
json.dump({"chapitres":C},open(sys.argv[1],"w",encoding="utf-8"),ensure_ascii=False,indent=1)
print(len(C),"chapitres;", sum(1 for c in C if c["decision"]["id"]),"décisions")

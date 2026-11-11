using UnityEngine;

public partial class SceneBootstrapper
{
    private Material officeStock,officeSteel,officeRed;
    private void BuildOfficeScenography(Transform parent)
    {
        var root=new GameObject("06 / An office that remembers").transform;root.SetParent(parent,false);
        officeStock=CreateMat("Office / board stock",new Color(.79f,.765f,.68f),0);officeStock.SetFloat("_Smoothness",.04f);
        officeStock.SetTexture("_BaseMap",paperGrain);officeStock.SetTextureScale("_BaseMap",new Vector2(2,2));
        officeSteel=CreateMat("Office / graphite steel",new Color(.12f,.135f,.13f),0);officeSteel.SetFloat("_Smoothness",.28f);
        officeRed=CreateMat("Office / red enamel",new Color(.66f,.075f,.045f),0);officeRed.SetFloat("_Smoothness",.25f);
        root.gameObject.AddComponent<ExhibitionResourceLifetime>().Own(officeStock,officeSteel,officeRed);
        var visible=new GameObject("Office / working bays").transform;visible.SetParent(root,false);
        var desks=new Transform[2];var incoming=new GameObject[2][];var outgoing=new GameObject[2];var written=new GameObject[2];var taskBands=new GameObject[2];
        var pencilNotes=new GameObject[2];var pencilCrosses=new GameObject[2];
        var returnedBands=new GameObject[2];var deskPens=new Transform[2];
        Transform workCup=null,workLamp=null;
        GameObject clutter=null,borrowed=null,original=null,contacts=null,printout=null;Transform handset=null;
        for(int voice=0;voice<2;voice++)
        {
            var desk=new GameObject(voice==0?"01 / Fang's print desk":"02 / Chuan's writing desk").transform;desk.SetParent(visible,false);
            desk.localPosition=voice==0?new Vector3(-8.35f,0,4.1f):new Vector3(8.55f,0,3.7f);desks[voice]=desk;
            OfficeBox("Bay / paper mat",desk,new Vector3(0,.014f,0),new Vector3(3.3f,.02f,3.4f),officeStock,false);
            OfficeBox("Desk / top",desk,new Vector3(0,1.01f,0),new Vector3(2.35f,.13f,1.06f),officeStock,true);
            OfficeBox("Desk / front edge",desk,new Vector3(0,.96f,-.52f),new Vector3(2.35f,.055f,.035f),officeSteel,false);
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)
                OfficeBox("Desk / steel leg",desk,new Vector3(x*1.02f,.47f,z*.39f),new Vector3(.06f,.94f,.06f),officeSteel,true);
            OfficeBox("Desk / crossbar",desk,new Vector3(0,.32f,.39f),new Vector3(2.05f,.045f,.045f),voice==0?officeRed:officeSteel,false);
            OfficeChair(desk,new Vector3(.12f,0,.99f),0,voice==0?officeRed:officeSteel);
            CasePrint(voice==0?"FANG LAN / PRINT PICKUP":"HE CHUAN / CURRENT DRAFT",desk,new Vector3(0,.48f,-.57f),.09f,ExhibitionDesign.Ink);
            var lamp=OfficeLamp(desk,new Vector3(voice==0?.92f:-.86f,1.08f,voice==0?.39f:.2f),voice==0?officeRed:officeSteel);if(voice==1)workLamp=lamp;
            incoming[voice]=new GameObject[2];
            var tray=new GameObject("Desk / incoming tray").transform;tray.SetParent(desk,false);tray.localPosition=new Vector3(voice==0?.68f:.76f,1.09f,-.12f);
            OfficeBox("Tray / base",tray,Vector3.zero,new Vector3(.67f,.025f,.67f),officeSteel,false);
            OfficeBox("Tray / left",tray,new Vector3(-.33f,.055f,0),new Vector3(.025f,.11f,.67f),officeSteel,false);
            OfficeBox("Tray / right",tray,new Vector3(.33f,.055f,0),new Vector3(.025f,.11f,.67f),officeSteel,false);
            for(int part=0;part<2;part++)incoming[voice][part]=OfficePaper(tray,new Vector3(part*.025f,.035f+part*.017f,-.015f),new Vector2(.56f,.58f),part==0?"01 / FACT":"02 / PROPOSAL",part==0?ExhibitionDesign.Ink:ExhibitionDesign.Red,part==0?-4:3);
            taskBands[voice]=OfficeBox("Tray / task still assigned",tray,new Vector3(0,.084f,.02f),new Vector3(.61f,.012f,.10f),officeRed,false);
            returnedBands[voice]=OfficeBox("Tray / returned band in motion",tray,new Vector3(0,.084f,.02f),new Vector3(.61f,.012f,.10f),officeRed,false);returnedBands[voice].SetActive(false);
            outgoing[voice]=OfficePaper(desk,new Vector3(voice==0?-.02f:.16f,1.084f,-.06f),new Vector2(voice==0?.60f:.44f,.60f),"OUT / 0"+(voice+1),ExhibitionDesign.Ink,-4);
            written[voice]=OfficePaper(desk,new Vector3(voice==0?-.04f:.14f,1.102f,-.04f),new Vector2(voice==0?.57f:.42f,.56f),"REPLY / REVERSE",ExhibitionDesign.Red,3);
            pencilNotes[voice]=OfficePaper(desk,new Vector3(voice==0?.02f:.18f,1.12f,-.21f),new Vector2(.37f,.24f),"YOU GUARANTEE",ExhibitionDesign.Ink,9);
            pencilCrosses[voice]=OfficeBox("Promise / corrected line",pencilNotes[voice].transform,new Vector3(0,.016f,0),new Vector3(.40f,.007f,.012f),officeRed,false);pencilCrosses[voice].transform.localRotation=Quaternion.Euler(0,-8,0);
            var reader=new GameObject("Desk / paper reading target");reader.transform.SetParent(desk,false);
            var trigger=reader.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.center=new Vector3(0,1.15f,-.03f);trigger.size=new Vector3(2.39f,.8f,1.13f);
            reader.AddComponent<OfficeDeskStation>().Configure(voice);
            if(voice==0)
            {
                handset=OfficePhone(desk,new Vector3(-.69f,1.09f,-.08f));
                OfficePickupSlip(desk);workCup=OfficeCup(desk,new Vector3(-.1f,1.09f,.33f));deskPens[voice]=OfficePencil(desk,new Vector3(.28f,1.095f,.30f));
                original=OfficePaper(desk,new Vector3(.2f,1.17f,.28f),new Vector2(.56f,.68f),"FRI / DATED ORIGINAL",ExhibitionDesign.Red,-5);
                OfficeBox("Original / binder",original.transform,new Vector3(0,.026f,.27f),new Vector3(.15f,.05f,.07f),officeSteel,false);
                contacts=OfficePaper(desk,new Vector3(-.15f,1.17f,.02f),new Vector2(.70f,.64f),"CONTACT / FANG LAN",ExhibitionDesign.Red,7);
                var oldContact=OfficePaper(contacts.transform,new Vector3(-.06f,-.015f,.06f),new Vector2(.68f,.61f),"COURIER / OLD COPY",ExhibitionDesign.Ink,-5);
                OfficeBox("Old contact / void rule",oldContact.transform,new Vector3(0,.014f,0),new Vector3(.57f,.008f,.012f),officeRed,false);
            }
            else
            {
                OfficeMonitor(desk);
                var pile=new GameObject("Chuan / papers before clearing").transform;pile.SetParent(desk,false);
                for(int i=0;i<4;i++)OfficePaper(pile,new Vector3(-.42f+i*.025f,1.08f+i*.024f,-.13f+i*.045f),new Vector2(.52f,.58f),i==3?"DRAFT / FIRST PARAGRAPH":"",ExhibitionDesign.Ink,-12+i*7);
                clutter=pile.gameObject;
                borrowed=OfficeChair(desk,new Vector3(-.87f,0,-1.05f),156,officeRed);
                printout=OfficePaper(desk,new Vector3(-.49f,1.09f,-.07f),new Vector2(.60f,.75f),"REVIEW / 14:30",ExhibitionDesign.Red,-6);
                deskPens[voice]=OfficePencil(desk,new Vector3(-.42f,1.123f,-.25f));
            }
        }
        var carried=new GameObject[8];
        for(int i=0;i<8;i++)carried[i]=OfficePaper(visible,new Vector3(-7.02f+(i%2)*.017f,.71f+i*.015f,-1.22f+i*.006f),new Vector2(.36f,.24f),"",ExhibitionDesign.Ink,i%2==0?-6:4);
        var window=new GameObject("Office / registration window").transform;window.SetParent(visible,false);window.localPosition=new Vector3(8.7f,4.9f,16.35f);
        OfficeBox("Window / warm reveal",window,Vector3.zero,new Vector3(4.2f,3.0f,.04f),officeStock,false);
        for(int i=0;i<4;i++)OfficeBox("Window / mullion",window,new Vector3(-2.1f+i*1.4f,0,-.07f),new Vector3(.065f,3.12f,.12f),officeSteel,false);
        for(int i=-1;i<=1;i++)OfficeBox("Window / transom",window,new Vector3(0,i*1.5f,-.07f),new Vector3(4.26f,.055f,.12f),officeSteel,false);
        OfficeFloorLabel(visible,new Vector3(-4.8f,.032f,2.7f),"01 / FANG LAN");OfficeFloorLabel(visible,new Vector3(4.8f,.033f,2.7f),"02 / HE CHUAN");
        var office=root.gameObject.AddComponent<OfficeScenography>();office.Configure(visible.gameObject,desks,incoming,outgoing,written,taskBands,pencilNotes,pencilCrosses,carried,clutter,borrowed,original,contacts,printout,handset,caseExitLegend);
        office.ConfigureDeskReactions(returnedBands,deskPens);
        BuildOfficeAftermath(visible,office,desks,deskPens[1].parent);
        BuildOfficeRecipientView(office,desks);
        BuildOfficePaperTraces(visible,office,desks);
        office.ConfigureWorkingProps(workCup,workLamp);
        BuildOfficeReplyView(office,desks);
    }
    private GameObject OfficeBox(string name,Transform parent,Vector3 at,Vector3 size,Material material,bool solid)
    {var box=LocalBox(name,parent,at,size,material);if(!solid)StripColliders(box);return box;}
    private GameObject OfficeCylinder(string name,Transform parent,Vector3 at,Vector3 scale,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=at;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;StripColliders(go);return go;
    }
    private GameObject OfficePaper(Transform parent,Vector3 at,Vector2 size,string caption,Color ink,float angle)
    {
        var page=new GameObject("Paper / "+caption).transform;page.SetParent(parent,false);page.localPosition=at;page.localRotation=Quaternion.Euler(0,angle,0);
        OfficeBox("Paper / stock",page,Vector3.zero,new Vector3(size.x,.012f,size.y),officeStock,false);
        for(int row=0;row<3;row++)OfficeBox("Paper / printed line",page,new Vector3(-size.x*.06f,.008f,size.y*(.10f-row*.14f)),new Vector3(size.x*(row==2?.45f:.73f),.004f,.008f),printInk,false);
        if(caption.Length>0){var print=CasePrint(caption,page,new Vector3(0,.014f,size.y*.29f),Mathf.Min(.046f,size.x/Mathf.Max(1,caption.Length)*1.5f),ink);print.transform.localRotation=Quaternion.Euler(90,0,0);}
        return page.gameObject;
    }
    private GameObject OfficeChair(Transform parent,Vector3 at,float yaw,Material material)
    {
        var chair=new GameObject("Office / a real chair").transform;chair.SetParent(parent,false);chair.localPosition=at;chair.localRotation=Quaternion.Euler(0,yaw,0);
        OfficeBox("Chair / seat",chair,new Vector3(0,.49f,0),new Vector3(.64f,.085f,.63f),material,true);
        OfficeBox("Chair / back",chair,new Vector3(0,.91f,.28f),new Vector3(.64f,.46f,.055f),material,true);
        for(int x=-1;x<=1;x+=2)OfficeBox("Chair / back rail",chair,new Vector3(x*.25f,.73f,.28f),new Vector3(.04f,.50f,.04f),officeSteel,false);
        for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)OfficeBox("Chair / leg",chair,new Vector3(x*.24f,.24f,z*.24f),new Vector3(.045f,.48f,.045f),officeSteel,false);
        return chair.gameObject;
    }
    private Transform OfficeLamp(Transform parent,Vector3 at,Material material)
    {
        var lamp=new GameObject("Office / task lamp").transform;lamp.SetParent(parent,false);lamp.localPosition=at;
        OfficeCylinder("Lamp / foot",lamp,new Vector3(0,.025f,0),new Vector3(.26f,.025f,.26f),material);
        OfficeBox("Lamp / stem",lamp,new Vector3(0,.24f,.03f),new Vector3(.03f,.44f,.03f),officeSteel,false);
        var shade=OfficeCylinder("Lamp / shade",lamp,new Vector3(-.08f,.46f,-.05f),new Vector3(.28f,.065f,.28f),material);shade.transform.localRotation=Quaternion.Euler(0,0,22);
        var glow=CreateLight("Office / paper bounce",Vector3.zero,new Color(1,.87f,.64f),.42f,2.8f,lamp);glow.transform.localPosition=new Vector3(-.08f,.30f,-.13f);glow.shadows=LightShadows.None;
        return lamp;
    }
    private Transform OfficeCup(Transform parent,Vector3 at)
    {
        var cup=new GameObject("Fang / movable coffee cup").transform;cup.SetParent(parent,false);cup.localPosition=at;
        OfficeCylinder("Fang / coffee cup",cup,Vector3.up*.09f,new Vector3(.17f,.09f,.17f),officeRed);
        OfficeCylinder("Coffee / dark surface",cup,Vector3.up*.183f,new Vector3(.13f,.002f,.13f),printInk);
        OfficeBox("Cup / handle",cup,new Vector3(.12f,.1f,0),new Vector3(.08f,.08f,.04f),officeRed,false);return cup;
    }
    private Transform OfficePhone(Transform parent,Vector3 at)
    {
        var phone=new GameObject("Fang / desk telephone").transform;phone.SetParent(parent,false);phone.localPosition=at;
        OfficeBox("Telephone / base",phone,new Vector3(0,.055f,0),new Vector3(.51f,.11f,.38f),officeSteel,false);
        OfficeCylinder("Telephone / dial",phone,new Vector3(0,.116f,-.045f),new Vector3(.23f,.009f,.23f),officeStock);
        OfficeCylinder("Telephone / dial centre",phone,new Vector3(0,.128f,-.045f),new Vector3(.11f,.004f,.11f),officeSteel);
        var receiver=new GameObject("Telephone / movable receiver").transform;receiver.SetParent(phone,false);receiver.localPosition=new Vector3(0,.18f,.12f);
        OfficeBox("Receiver / grip",receiver,Vector3.zero,new Vector3(.42f,.065f,.075f),officeSteel,false);
        for(int x=-1;x<=1;x+=2)OfficeCylinder("Receiver / earpiece",receiver,new Vector3(x*.21f,-.025f,0),new Vector3(.14f,.055f,.14f),officeSteel);
        var cord=new GameObject("Telephone / coiled cord").AddComponent<LineRenderer>();cord.transform.SetParent(phone,false);cord.useWorldSpace=false;cord.sharedMaterial=printInk;cord.widthMultiplier=.012f;cord.positionCount=40;cord.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        for(int i=0;i<40;i++){float t=i/39f;cord.SetPosition(i,Vector3.Lerp(new Vector3(-.21f,.155f,.12f),new Vector3(-.24f,.055f,.08f),t)-Vector3.up*Mathf.Sin(t*Mathf.PI)*.25f);}
        return receiver;
    }
    private void OfficeMonitor(Transform parent)
    {
        OfficeBox("Chuan / monitor stand",parent,new Vector3(-.22f,1.12f,.28f),new Vector3(.20f,.15f,.16f),officeSteel,false);
        OfficeBox("Chuan / monitor",parent,new Vector3(-.22f,1.48f,.29f),new Vector3(.98f,.65f,.07f),officeSteel,false);
        OfficeBox("Monitor / page",parent,new Vector3(-.22f,1.48f,.249f),new Vector3(.86f,.53f,.012f),printPaper,false);
        CasePrint("DRAFT 01",parent,new Vector3(-.22f,1.65f,.236f),.075f,ExhibitionDesign.Ink);
        for(int row=0;row<5;row++)OfficeBox("Monitor / paragraph",parent,new Vector3(-.27f,1.51f-row*.045f,.232f),new Vector3(row==4?.32f:.62f,.012f,.008f),printInk,false);
        OfficeBox("Keyboard / plate",parent,new Vector3(-.48f,1.09f,-.23f),new Vector3(.68f,.025f,.24f),officeSteel,false);
        for(int row=0;row<3;row++)OfficeBox("Keyboard / keys",parent,new Vector3(-.48f,1.108f,-.31f+row*.063f),new Vector3(.59f,.012f,.032f),officeStock,false);
    }
    private Transform OfficePencil(Transform parent,Vector3 at)
    {
        var anchor=new GameObject("Office / pencil rest").transform;anchor.SetParent(parent,false);anchor.localPosition=at;
        var pencil=OfficeBox("Office / pencil",anchor,Vector3.zero,new Vector3(.32f,.018f,.018f),officeRed,false);pencil.transform.localRotation=Quaternion.Euler(0,27,0);return pencil.transform;
    }
    private void OfficePickupSlip(Transform desk)
    {
        var slip=OfficePaper(desk,new Vector3(.05f,1.081f,.29f),new Vector2(.40f,.32f),"PRINT / 15:00",ExhibitionDesign.Ink,-3).transform;
        var ring=new GameObject("Pickup / red pencil circle").AddComponent<LineRenderer>();ring.transform.SetParent(slip,false);ring.useWorldSpace=false;ring.loop=true;ring.sharedMaterial=printRed;ring.positionCount=32;ring.widthMultiplier=.006f;ring.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        for(int i=0;i<32;i++){float a=i/32f*Mathf.PI*2;ring.SetPosition(i,new Vector3(.06f+Mathf.Cos(a)*.105f,.014f,-.015f+Mathf.Sin(a)*.055f));}
    }
    private void OfficeFloorLabel(Transform parent,Vector3 at,string label)
    {var print=CasePrint(label,parent,at,.17f,ExhibitionDesign.Ink);print.transform.localRotation=Quaternion.Euler(90,0,0);}
}

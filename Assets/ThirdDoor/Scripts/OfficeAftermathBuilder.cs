using UnityEngine;

public partial class SceneBootstrapper
{
    private void BuildOfficeAftermath(Transform visible,OfficeScenography office,Transform[] desks,Transform penRest)
    {
        var rail=new GameObject("Office / editions left on the red screen").transform;rail.SetParent(visible,false);rail.localPosition=new Vector3(-7.25f,2.85f,3.8f);rail.localRotation=Quaternion.Euler(0,-5,0);
        for(int x=-1;x<=1;x+=2)OfficeBox("Edition / hanging rail",rail,new Vector3(x*.60f,1.30f,.04f),new Vector3(.018f,.65f,.018f),officeSteel,false);
        OfficeBox("Edition / carbon border",rail,Vector3.zero,new Vector3(1.86f,2.03f,.045f),officeSteel,false);
        OfficeBox("Edition / paper face",rail,new Vector3(0,0,-.03f),new Vector3(1.76f,1.93f,.015f),officeStock,false);
        var backCopy=OfficeBox("Edition / second copy",rail,new Vector3(.1f,-.08f,.04f),new Vector3(1.79f,1.95f,.014f),officeStock,false);backCopy.transform.localRotation=Quaternion.Euler(0,0,-5);
        CasePrint("FANG'S NOTICE / CURRENT PLAN",rail,new Vector3(0,.82f,-.05f),.075f,ExhibitionDesign.Ink);
        var heading=CasePrint("",rail,new Vector3(0,.45f,-.05f),.19f,ExhibitionDesign.Red);
        var details=CasePrint("",rail,new Vector3(0,.08f,-.05f),.15f,ExhibitionDesign.Ink);
        var footer=CasePrint("",rail,new Vector3(0,-.65f,-.05f),.075f,ExhibitionDesign.Ink);
        OfficeBox("Edition / rule",rail,new Vector3(0,-.43f,-.05f),new Vector3(1.44f,.018f,.008f),officeRed,false);
        var promise=new GameObject("Edition / pencil margin").transform;promise.SetParent(rail,false);promise.localPosition=new Vector3(0,-.27f,-.06f);
        CasePrint("YOU GUARANTEE",promise,Vector3.zero,.11f,ExhibitionDesign.Ink);
        var strike=OfficeBox("Edition / actual correction",promise,new Vector3(0,0,-.012f),new Vector3(1.4f,.022f,.01f),officeRed,false);strike.transform.localRotation=Quaternion.Euler(0,0,-7);
        var target=rail.gameObject.AddComponent<BoxCollider>();target.isTrigger=true;target.center=new Vector3(0,0,-.13f);target.size=new Vector3(1.9f,2.06f,.24f);
        rail.gameObject.AddComponent<OfficeAftermathStation>();

        var cues=new TextMesh[2];var plates=new GameObject[2];
        foreach(var door in FindObjectsOfType<DoorDialogue>())
        {
            if(door.Actor==DialogueActor.ExitDoor)continue;int voice=door.Actor==DialogueActor.RedDoor?0:1;
            var plate=new GameObject("Office / what this person needs first").transform;plate.SetParent(visible,false);plate.SetPositionAndRotation(door.transform.TransformPoint(new Vector3(0,1.40f,-.26f)),door.transform.rotation);plates[voice]=plate.gameObject;
            OfficeBox("Door note / paper",plate,Vector3.zero,new Vector3(1.97f,.34f,.016f),officeStock,false);
            cues[voice]=CasePrint("",plate,new Vector3(0,0,-.014f),.095f,ExhibitionDesign.Ink);
        }
        var contact=new GameObject("Chuan / contact card by the screen").transform;contact.SetParent(desks[1],false);contact.localPosition=new Vector3(.72f,1.53f,.36f);
        OfficeBox("Contact / paper",contact,Vector3.zero,new Vector3(.79f,.53f,.016f),officeStock,false);
        OfficeBox("Contact / monitor clip",contact,new Vector3(-.41f,.18f,-.02f),new Vector3(.16f,.06f,.14f),officeSteel,false);
        CasePrint("CONTACT",contact,new Vector3(0,.18f,-.014f),.068f,ExhibitionDesign.Ink);
        var contactName=CasePrint("COURIER / OLD",contact,new Vector3(0,-.015f,-.014f),.085f,ExhibitionDesign.Red);
        var oldContact=OfficePaper(desks[1],new Vector3(.71f,1.09f,.28f),new Vector2(.55f,.32f),"COURIER / OLD ENTRY",ExhibitionDesign.Ink,-3);
        var oldEdition=OfficePaper(desks[1],new Vector3(.60f,1.087f,.28f),new Vector2(.55f,.36f),"ROOM A / OLD COPY",ExhibitionDesign.Ink,4);
        var blankBack=OfficeBox("Old edition / blank reverse",desks[1],new Vector3(.60f,1.091f,.28f),new Vector3(.55f,.012f,.36f),officeStock,false);blankBack.transform.localRotation=Quaternion.Euler(0,4,0);
        var screenTitle=desks[1].Find("DRAFT 01");
        var monitor=screenTitle!=null?screenTitle.GetComponent<TextMesh>():null;
        // WorldPrint names can include the type label; find only the authored monitor heading.
        if(monitor==null)foreach(var text in desks[1].GetComponentsInChildren<TextMesh>(true))if(text.text=="DRAFT 01"){monitor=text;break;}
        office.ConfigureAftermath(rail.gameObject,heading,details,footer,backCopy,promise.gameObject,strike,plates,cues,contact.gameObject,contactName,oldContact,oldEdition,blankBack,monitor,penRest);
    }
}

using UnityEngine;
using static ExhibitionDesign;

public partial class SceneBootstrapper
{
    private void BuildOfficeOwnAnswers(OfficeScenography room,Transform[] desks,GameObject[] replyBoards)
    {
        var pages=new GameObject[2];var marks=new GameObject[2];var strikes=new GameObject[2];var labels=new TextMesh[2];
        var leaves=new Transform[2];
        for(int v=0;v<2;v++)
        {
            var group=new GameObject("Desk / owner's separate answer").transform;group.SetParent(desks[v],false);pages[v]=group.gameObject;
            float side=v==0?1:-1;
            OfficeBox("Own answer / support standoff",group,new Vector3(side*1.18f,1.50f,-.0325f),new Vector3(.025f,.025f,.135f),officeSteel,false);
            OfficeBox("Own answer / support arm",group,new Vector3(side*1.01f,1.50f,-.10f),new Vector3(.37f,.025f,.025f),officeSteel,false);
            var board=replyBoards[v].transform;var page=new GameObject("Own answer / clipped leaf").transform;page.SetParent(group,false);page.localPosition=board.localPosition+board.localRotation*new Vector3(v==0?-.47f:.47f,.04f,-.06f);page.localRotation=board.localRotation;leaves[v]=page;
            OfficeBox("Own answer / retained paper",page,Vector3.zero,new Vector3(.36f,.30f,.014f),printPaper,false);
            OfficeBox("Own answer / edge clip",page,new Vector3(v==0?.16f:-.16f,.13f,.01f),new Vector3(.035f,.075f,.065f),officeRed,false);
            labels[v]=CasePrint("",page,new Vector3(0,.09f,-.015f),.029f,Red);
            CasePrint("OWN / 03",page,new Vector3(0,-.102f,-.015f),.033f,Ink);
            var box=new GameObject("Own answer / ink mark").transform;box.SetParent(page,false);box.localPosition=new Vector3(0,-.012f,-.019f);marks[v]=box.gameObject;
            var foot=OfficeBox("Own answer / ink foot",box,new Vector3(-.028f,-.010f,0),new Vector3(.065f,.017f,.005f),officeRed,false);foot.transform.localRotation=Quaternion.Euler(0,0,-43);
            var arm=OfficeBox("Own answer / ink arm",box,new Vector3(.020f,.015f,0),new Vector3(.12f,.017f,.005f),officeRed,false);arm.transform.localRotation=Quaternion.Euler(0,0,42);
            strikes[v]=OfficeBox("Own answer / obsolete strike",page,new Vector3(0,-.012f,-.030f),new Vector3(.23f,.013f,.005f),officeSteel,false);
            OfficeBox("Own answer / blank signing rule",page,new Vector3(0,-.060f,-.014f),new Vector3(.26f,.007f,.004f),officeSteel,false);
        }
        OfficeBox("Stamp / ink pad",desks[0],new Vector3(-.35f,1.080f,-.455f),new Vector3(.17f,.010f,.15f),officeSteel,false);
        var stamp=new GameObject("Fang / own invitation stamp").transform;stamp.SetParent(desks[0],false);stamp.localPosition=new Vector3(-.35f,1.094f,-.455f);
        OfficeBox("Stamp / ink sole",stamp,Vector3.zero,new Vector3(.13f,.018f,.12f),officeSteel,false);
        OfficeBox("Stamp / red handle",stamp,new Vector3(0,.055f,0),new Vector3(.055f,.10f,.055f),officeRed,false);
        OfficeBox("Stamp / grip",stamp,new Vector3(0,.105f,0),new Vector3(.11f,.035f,.075f),officeRed,false);
        room.ConfigureOwnAnswers(pages,marks,strikes,labels,stamp,leaves);
    }
}

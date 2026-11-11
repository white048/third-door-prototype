using UnityEngine;
using static ExhibitionDesign;

public partial class SceneBootstrapper
{
    private void BuildOfficePaperTraces(Transform visible,OfficeScenography office,Transform[] desks)
    {
        var roots=new GameObject[2];var clips=new GameObject[2];var splits=new GameObject[2];var open=new GameObject[2];
        var assigned=new GameObject[2];var returned=new GameObject[2];var archives=new GameObject[2];var oldPieces=new GameObject[2][];
        var heads=new TextMesh[2];var captions=new TextMesh[2];
        for(int v=0;v<2;v++)
        {
            var root=new GameObject("Desk / traces of delivery").transform;root.SetParent(desks[v],false);roots[v]=root.gameObject;
            var clip=TraceClip(root,new Vector3(v==0?.68f:.76f,1.185f,.14f),officeSteel);clips[v]=clip.gameObject;
            var twin=new GameObject("Paper / separate arrivals").transform;twin.SetParent(root,false);splits[v]=twin.gameObject;
            TraceClip(twin,new Vector3(v==0?.44f:.52f,1.18f,-.10f),officeRed);
            TraceClip(twin,new Vector3(v==0?.91f:.99f,1.20f,.06f),officeSteel);
            var corner=OfficeBox("Paper / open corner",root,new Vector3(v==0?.91f:.99f,1.19f,.03f),new Vector3(.13f,.008f,.17f),printPaper,false);
            corner.transform.localRotation=Quaternion.Euler(0,6,-32);open[v]=corner;
            assigned[v]=OfficePaper(root,new Vector3(.78f,1.16f,-.39f),new Vector2(.43f,.17f),"NEXT / VIA YOU",Red,3);
            returned[v]=OfficePaper(root,new Vector3(v==0?.30f:.35f,1.108f,.24f),new Vector2(.48f,.22f),v==0?"NEXT / FANG":"NEXT / CHUAN",Red,-3);
            OfficeBox("Returned / folder spine",returned[v].transform,new Vector3(0,-.020f,0),new Vector3(.45f,.028f,.20f),officeStock,false);
            var docket=new GameObject("Desk / previous trip pocket").transform;docket.SetParent(root,false);
            docket.localPosition=new Vector3(v==0?-1.27f:1.27f,1.36f,.12f);docket.localRotation=Quaternion.Euler(-8,v==0?9:-9,0);archives[v]=docket.gameObject;
            OfficeBox("Previous / back",docket,Vector3.zero,new Vector3(.52f,.55f,.025f),officeSteel,false);
            OfficeBox("Previous / paper",docket,new Vector3(0,.015f,-.023f),new Vector3(.47f,.49f,.012f),officeStock,false);
            heads[v]=CasePrint("",docket,new Vector3(0,.19f,-.036f),.046f,Ink);
            captions[v]=CasePrint("",docket,new Vector3(0,-.19f,-.036f),.040f,Red);
            oldPieces[v]=new GameObject[2];
            for(int p=0;p<2;p++)
            {
                var piece=new GameObject("Previous / actually received item "+p).transform;piece.SetParent(docket,false);piece.localPosition=new Vector3((p==0?-.10f:.10f),-.01f,-.04f);oldPieces[v][p]=piece.gameObject;
                OfficeBox("Previous / folded copy",piece,Vector3.zero,new Vector3(.16f,.23f,.012f),printPaper,false);
                for(int row=0;row<3;row++)OfficeBox("Previous / line",piece,new Vector3(0,.055f-row*.04f,-.009f),new Vector3(.12f,.007f,.006f),p==0?officeSteel:officeRed,false);
                CasePrint(p==0?"01":"02",piece,new Vector3(0,-.055f,-.012f),.044f,p==0?Ink:Red);
            }
        }
        var canvas=GameObject.Find("Exhibition / Graphic system").transform;
        var paper=Block(canvas,"Office aside paper",new Vector2(1035,115),new Vector2(815,155),Paper);
        Block(paper.transform,"Aside red edge",Vector2.zero,new Vector2(5,155),Red);
        var name=Type(paper.transform,"Office aside speaker","",new Vector2(25,14),new Vector2(765,29),19,Red,chineseUiFont);
        var line=Type(paper.transform,"Office aside words","",new Vector2(25,52),new Vector2(765,89),24,Ink,chineseUiFont);
        var group=paper.gameObject.AddComponent<CanvasGroup>();var aside=paper.gameObject.AddComponent<OfficeAsideView>();aside.Configure(office,group,name,line);
        office.ConfigurePaperTraces(roots,clips,splits,open,assigned,returned,archives,oldPieces,heads,captions,aside);
    }
    private Transform TraceClip(Transform parent,Vector3 at,Material material)
    {
        var clip=new GameObject("Paper / working binder").transform;clip.SetParent(parent,false);clip.localPosition=at;
        OfficeBox("Binder / jaw",clip,Vector3.zero,new Vector3(.16f,.042f,.09f),material,false);
        for(int s=-1;s<=1;s+=2)
        {
            OfficeBox("Binder / wire upright",clip,new Vector3(s*.054f,.055f,.025f),new Vector3(.009f,.09f,.009f),officeSteel,false);
        }
        OfficeBox("Binder / wire bridge",clip,new Vector3(0,.096f,.025f),new Vector3(.118f,.009f,.009f),officeSteel,false);
        return clip;
    }
}

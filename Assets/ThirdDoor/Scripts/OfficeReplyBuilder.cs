using UnityEngine;
using static ExhibitionDesign;

public partial class SceneBootstrapper
{
    private void BuildOfficeReplyView(OfficeScenography office,Transform[] desks)
    {
        var roots=new GameObject[2];var addenda=new GameObject[2];var questions=new GameObject[2];var windows=new GameObject[2][];
        var heads=new TextMesh[2];var captions=new TextMesh[2];var extras=new TextMesh[2];
        for(int v=0;v<2;v++)
        {
            var docket=new GameObject("Desk / what I knew at reply").transform;docket.SetParent(desks[v],false);
            float side=v==0?1:-1;
            OfficeBox("Reply / desk edge clamp",desks[v],new Vector3(side*1.13f,1.075f,.035f),new Vector3(.11f,.075f,.18f),officeSteel,false);
            OfficeBox("Reply / bracket upright",desks[v],new Vector3(side*1.18f,1.29f,.035f),new Vector3(.035f,.43f,.035f),officeSteel,false);
            OfficeBox("Reply / bracket arm",desks[v],new Vector3(side*1.25f,1.48f,.035f),new Vector3(.17f,.035f,.035f),officeSteel,false);
            docket.localPosition=new Vector3(v==0?1.30f:-1.30f,1.48f,-.04f);docket.localRotation=Quaternion.Euler(-10,v==0?-12:12,0);roots[v]=docket.gameObject;
            OfficeBox("Reply / backing",docket,Vector3.zero,new Vector3(.55f,.48f,.025f),officeSteel,false);
            OfficeBox("Reply / retained sheet",docket,new Vector3(0,0,-.023f),new Vector3(.50f,.43f,.012f),officeStock,false);
            heads[v]=CasePrint("",docket,new Vector3(0,.155f,-.038f),.045f,Ink);
            captions[v]=CasePrint("",docket,new Vector3(0,-.15f,-.038f),.037f,Red);
            windows[v]=new GameObject[2];
            for(int p=0;p<2;p++)
            {
                float x=p==0?-.115f:.115f;
                OfficeBox("Reply / empty outline",docket,new Vector3(x,.005f,-.035f),new Vector3(.17f,.14f,.012f),officeSteel,false);
                OfficeBox("Reply / blank window",docket,new Vector3(x,.005f,-.044f),new Vector3(.15f,.12f,.008f),officeStock,false);
                windows[v][p]=OfficeBox("Reply / heard item "+p,docket,new Vector3(x,.005f,-.051f),new Vector3(.13f,.10f,.006f),p==0?officeSteel:officeRed,false);
                CasePrint(p==0?"01":"02",docket,new Vector3(x,-.091f,-.039f),.036f,Ink);
            }
            var question=new GameObject("Reply / pencilled question").transform;question.SetParent(docket,false);question.localPosition=new Vector3(0,.005f,-.062f);questions[v]=question.gameObject;
            OfficeBox("Reply / question paper",question,Vector3.zero,new Vector3(.40f,.10f,.008f),officeStock,false);
            CasePrint("?",question,new Vector3(0,0,-.010f),.075f,Red);
            var extra=new GameObject("Reply / later arrival kept separate").transform;extra.SetParent(docket,false);extra.localPosition=new Vector3(.055f,-.275f,-.05f);extra.localRotation=Quaternion.Euler(0,0,-6);addenda[v]=extra.gameObject;
            OfficeBox("Later / separate leaf",extra,Vector3.zero,new Vector3(.45f,.15f,.014f),printPaper,false);
            OfficeBox("Later / red clip",extra,new Vector3(-.19f,.07f,-.01f),new Vector3(.035f,.07f,.025f),officeRed,false);
            extras[v]=CasePrint("",extra,new Vector3(0,-.008f,-.013f),.037f,Ink);
        }
        office.ConfigureReplyView(roots,addenda,questions,windows,heads,captions,extras);
        BuildOfficeOwnAnswers(office,desks,roots);
    }
}

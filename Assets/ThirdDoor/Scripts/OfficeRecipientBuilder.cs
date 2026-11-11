using UnityEngine;

public partial class SceneBootstrapper
{
    private void BuildOfficeRecipientView(OfficeScenography office,Transform[] desks)
    {
        var slips=new GameObject[2];var heads=new TextMesh[2];var memories=new TextMesh[2];
        for(int v=0;v<2;v++)
        {
            var slip=new GameObject("Desk / recipient's margin").transform;slip.SetParent(desks[v],false);slip.localPosition=new Vector3(0,.78f,-.58f);slips[v]=slip.gameObject;
            OfficeBox("Margin / paper",slip,Vector3.zero,new Vector3(2.02f,.36f,.018f),officeStock,false);
            OfficeBox("Margin / red edge",slip,new Vector3(-.965f,0,-.014f),new Vector3(.035f,.33f,.01f),officeRed,false);
            for(int x=-1;x<=1;x+=2)OfficeBox("Margin / clip",slip,new Vector3(x*.86f,.17f,-.006f),new Vector3(.10f,.11f,.045f),officeSteel,false);
            heads[v]=CasePrint("",slip,new Vector3(0,.052f,-.022f),.105f,ExhibitionDesign.Ink);
            memories[v]=CasePrint("",slip,new Vector3(0,-.095f,-.022f),.066f,ExhibitionDesign.Red);
        }
        office.ConfigureRecipientView(slips,heads,memories);
        BuildOfficeClosingView(desks[0].parent,office,desks,slips);
    }
}

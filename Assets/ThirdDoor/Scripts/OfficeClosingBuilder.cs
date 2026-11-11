using UnityEngine;

public partial class SceneBootstrapper
{
    private void BuildOfficeClosingView(Transform visible,OfficeScenography office,Transform[] desks,GameObject[] slips)
    {
        var frames=new GameObject[2];var checks=new GameObject[2];
        for(int v=0;v<2;v++)
        {
            var frame=new GameObject("Margin / owner's own box").transform;frame.SetParent(slips[v].transform,false);frame.localPosition=new Vector3(.89f,.05f,-.03f);frames[v]=frame.gameObject;
            for(int side=-1;side<=1;side+=2)
            {OfficeBox("Own box / upright",frame,new Vector3(side*.065f,0,0),new Vector3(.008f,.14f,.008f),officeSteel,false);OfficeBox("Own box / rule",frame,new Vector3(0,side*.065f,0),new Vector3(.14f,.008f,.008f),officeSteel,false);}
            var tick=new GameObject("Own box / actual answer").transform;tick.SetParent(frame,false);checks[v]=tick.gameObject;
            var shortLine=OfficeBox("Own box / check foot",tick,new Vector3(-.025f,-.018f,-.012f),new Vector3(.06f,.018f,.008f),officeRed,false);shortLine.transform.localRotation=Quaternion.Euler(0,0,-45);
            var longLine=OfficeBox("Own box / check arm",tick,new Vector3(.023f,.012f,-.012f),new Vector3(.105f,.018f,.008f),officeRed,false);longLine.transform.localRotation=Quaternion.Euler(0,0,48);
            frame.gameObject.SetActive(false);
        }
        var pencilCase=new GameObject("Chuan / pen case at closing").transform;pencilCase.SetParent(desks[1],false);pencilCase.localPosition=new Vector3(.32f,1.078f,.35f);pencilCase.localRotation=Quaternion.Euler(0,27,0);
        OfficeBox("Pen case / base",pencilCase,Vector3.zero,new Vector3(.4f,.018f,.075f),officeSteel,false);
        for(int side=-1;side<=1;side+=2)OfficeBox("Pen case / lip",pencilCase,new Vector3(0,.015f,side*.035f),new Vector3(.4f,.035f,.008f),officeSteel,false);
        var envelope=OfficePaper(visible,new Vector3(-5.55f,.688f,-1.2f),new Vector2(.57f,.38f),"THIS TRIP / UNFINISHED",ExhibitionDesign.Ink,-8);
        OfficeBox("Rest envelope / crease",envelope.transform,new Vector3(0,.013f,0),new Vector3(.46f,.008f,.008f),officeSteel,false);
        office.ConfigureClosingView(frames,checks,pencilCase.gameObject,envelope);
        pencilCase.gameObject.SetActive(false);envelope.SetActive(false);
    }
}

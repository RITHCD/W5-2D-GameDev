using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    Image imgYou;
    Image imgCom;

    Text txtYou;
    Text txtCom;
    Text txtResult;

    int cntYou = 0;
    int cntCom = 0;

    private void InitGame()
    {
        imgYou = GameObject.Find("ImgYou").GetComponent<Image>();
        imgCom = GameObject.Find("ImgCom").GetComponent<Image>();
        txtYou = GameObject.Find("TxtYou").GetComponent<Text>();
        txtCom = GameObject.Find("TxtCom").GetComponent<Text>();

        GameObject resultObject = GameObject.Find("TxtResult_");
        if (resultObject == null)
        {
            resultObject = GameObject.Find("TxtResult");
        }
        txtResult = resultObject.GetComponent<Text>();
        txtResult.text = "Select the button below";
    }

    void Start()
    {
        InitGame();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void OnButtonClick(GameObject buttonObject)
    {
        Debug.Log(buttonObject.name + " clicked ");
        int you = int.Parse(buttonObject.name.Substring(0, 1));
        CheckResult(you);
    }

    void CheckResult(int yourResult)
    {
        Debug.Log("Your result is: " + yourResult);

        int comResult = Random.Range(1, 4);
        int k = yourResult - comResult;

        if (k == 0)
        {
            txtResult.text = "Draw.";
        }
        else if (k == 1 || k == -2)
        {
            txtResult.text = "You win.";
            cntYou++;
        }
        else
        {
            txtResult.text = "Computer win.";
            cntCom++;
        }

        SetResult(yourResult, comResult);
    }

    void SetResult(int you, int com)
    {
        imgYou.sprite = Resources.Load("img_" + you, typeof(Sprite)) as Sprite;
        imgCom.sprite = Resources.Load("img_" + com, typeof(Sprite)) as Sprite;
        imgCom.transform.localScale = new Vector3(-1, 1, 1);

        txtYou.text = cntYou.ToString();
        txtCom.text = cntCom.ToString();
    }

    public void OnBackClick()
    {
        SceneManager.LoadScene("MenuScene");
    }

    public void OnResetClick()
    {
        cntYou = 0;
        cntCom = 0;
        txtYou.text = "0";
        txtCom.text = "0";
        txtResult.text = "Select the button below";
    }
}
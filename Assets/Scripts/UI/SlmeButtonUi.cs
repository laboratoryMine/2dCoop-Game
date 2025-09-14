using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class SlmeButtonUi : MonoBehaviour
{
    public int slimeIndex;

    public Image highlightImage;



    public void OnClick()
    {
        CharacterClass.instance.SubmitChoiceServerRpc(NetworkManager.Singleton.LocalClientId, slimeIndex);
    }

    void Update()
    {
        var p1 = CharacterClass.instance.player1Choice.Value;
        var p2 = CharacterClass.instance.player2Choice.Value;

        highlightImage.enabled = (p1 == slimeIndex || p2 == slimeIndex);
    }

}

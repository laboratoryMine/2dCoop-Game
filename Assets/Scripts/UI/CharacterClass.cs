using Unity.Netcode;
using UnityEngine;

public class CharacterClass : NetworkBehaviour
{
    public static CharacterClass instance;

    public NetworkVariable<int> player1Choice = new NetworkVariable<int>(-1,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> player2Choice = new NetworkVariable<int>(-1,
      NetworkVariableReadPermission.Everyone,
      NetworkVariableWritePermission.Server);
    private void Awake()
    {
        instance = this;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitChoiceServerRpc(ulong clientId, int choiceIndex)
    {
        if (player1Choice.Value == choiceIndex || player2Choice.Value == choiceIndex)
        {
            // Already taken — allow switch
        }

        if (player1Choice.Value == -1 && clientId == NetworkManager.Singleton.ConnectedClientsIds[0])
            player1Choice.Value = choiceIndex;
        else if (player2Choice.Value == -1 && clientId == NetworkManager.Singleton.ConnectedClientsIds[1])
            player2Choice.Value = choiceIndex;


    }
}

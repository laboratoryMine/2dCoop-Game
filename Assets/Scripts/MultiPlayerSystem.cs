using UnityEngine;
using Unity.Netcode;
public class MultiPlayerSystem : MonoBehaviour
{

    public void Client()
    {
        NetworkManager.Singleton.StartClient();
    }


    public void Host()
    {
        NetworkManager.Singleton.StartHost();


    }

    public void Server()
    {
        NetworkManager.Singleton.StartServer();

    }

}

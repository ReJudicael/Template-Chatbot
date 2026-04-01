using System.Linq;
using UnityEngine;

public class UnlockMedia : MonoBehaviour
{
    public void Raise(string media)
    {
        var routes = GameManager.Instance.ListRoutes.Routes;
        var mediaToUnlock = routes
            .SelectMany(route => route.Medias)
            .FirstOrDefault(m => m.name == media);

        if (mediaToUnlock != null)
            mediaToUnlock.Unlock();
    }
}

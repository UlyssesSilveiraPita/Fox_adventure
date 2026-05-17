using UnityEngine;

public interface IFadeSystem
{
    void fade(); // metodo para chamar o fade
    bool getFadeComplete(); // metodo boleano que diz se o fade esta completo
    void fadeComplete();
}

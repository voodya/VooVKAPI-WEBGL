using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Voo.VKAPI;

public class TestVKView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _fio;
    [SerializeField] private TextMeshProUGUI _id;
    [SerializeField] private TextMeshProUGUI _nick;
    [SerializeField] private RawImage _avatar;

    public void Clear()
    {
        _avatar.texture = null;
        _fio.text = "";
        _id.text = "";
        _nick.text = "";
    }

    public void Configure(UserData data)
    {
        _fio.text = data.User.FirstName + " " + data.User.LastName;
        _id.text = data.User.Id.ToString();
        _nick.text = data.User.Nickname;
    }

    public async void SetPhoto(UserPhotoData data)
    {
        using (UnityWebRequest req = UnityWebRequest.Get(data.Response[0].PhotoMaxOrig))
        {
            await req.SendWebRequest();

            if(req.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = new Texture2D(1, 1);
                texture.LoadImage(req.downloadHandler.data);
                _avatar.texture = texture;
            }
        }
    }
}

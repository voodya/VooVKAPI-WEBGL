using UnityEngine;
using UnityEngine.UI;

namespace Voo.VKAPI
{
    public class TestVKCall : MonoBehaviour
    {
        [SerializeField] private Button _btnPhoto;
        [SerializeField] private Button _btnFriends;
        [SerializeField] private Button _btnLogin;
        [SerializeField] private Button _btnLogout;
        [SerializeField] private TestVKView _view;

        private string UserId;

        private void Awake()
        {
            VKAPI.AsyncInit();
            _btnLogin.onClick.AddListener(() => VKAPI.Login(OnLogin));
            _btnPhoto.onClick.AddListener(() => VKAPI.GetUserPhoto(UserId, HandlePhotoData));
            _btnFriends.onClick.AddListener(() => VKAPI.GetFriendsData(UserId, 10, HandleFriendsData));
            _btnLogout.onClick.AddListener(() => VKAPI.Logout(OnLogout));
        }

        private void HandleFriendsData(string rawData)
        {
            FriendsData data = VKAPI.ParseFriends(rawData);
        }

        private void HandlePhotoData(string rawData)
        {
            UserPhotoData data = VKAPI.ParseUserPhoto(rawData);
            _view.SetPhoto(data);
        }
        private void OnLogin(string rawData)
        {
            if(rawData != "Error")
            {
                UserData data = VKAPI.ParseUser(rawData);
                UserId = data.User.Id.ToString();
                _view.Configure(data);
            }
            else
            {
                Debug.LogError("Wrong login");
            }
            
        }

        private void OnLogout(string result)
        {
            if (result != "Error")
            {
                _view.Clear();
            }
            else
            {
                Debug.LogError("Wrong logout");
            }
        }
    }
}

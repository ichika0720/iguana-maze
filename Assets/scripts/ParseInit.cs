using Parse;

public class ParseInit : MonoBehaviour
{
    void Awake()
    {
        ParseClient.Initialize(new ParseClient.Configuration
        {
            ApplicationId = "YOUR_APP_ID",
            Server = "https://parseapi.back4app.com/",
            WindowsKey = "YOUR_CLIENT_KEY" // Unityの場合は Client Key を使う
        });
    }
}
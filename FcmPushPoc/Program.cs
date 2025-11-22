using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

const string ServiceAccountPath = "C:\\Projetos\\pocs\\FcmPushPoc\\FcmPushPoc\\firebase-auth-qas.json";
const string DeviceToken = "eXMlmEKgQoV13ez9pbpBoy:APA91bHokq2mvkIVt87bb_NDcoNDTgRkJSd58ohkY_GmpY0jWykFiTbx1oo5XgsC6ZFCttansMpFzXR7UgWXSXQFfxu5zmNXK0oEmgGO98QNkiKobm1pLqE";

if (!File.Exists(ServiceAccountPath))
{
	Console.WriteLine($"Service account file not found: {ServiceAccountPath}");
	return;
}

Console.WriteLine("Initializing Firebase App...");

var app = FirebaseApp.Create(new AppOptions()
{
	Credential = GoogleCredential.FromFile(ServiceAccountPath)
});

Console.WriteLine("Firebase App initialized.");

var message = new Message()
{
	Token = DeviceToken,
	Notification = new Notification()
	{
		Title = "Test Notification",
		Body = "This is a test notification sent from Firebase Cloud Messaging."
	},
	Data = new Dictionary<string, string>()
	{
		{ "title", "🔔 Notificação Web FCM (via data)" },
		{ "body",  "Mensagem recebida pelo Service Worker!" }
	}
};

try
{
	string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
	Console.WriteLine("Successfully sent message: " + response);
}
catch (Exception ex)
{
	Console.WriteLine("Error sending message: " + ex.Message);
	Console.WriteLine(ex);
}
finally
{
	app.Delete();
	Console.WriteLine("Firebase App deleted.");
}
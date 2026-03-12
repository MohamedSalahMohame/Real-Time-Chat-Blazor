//This line imports the server's SignalR library.
//This library allows creating a Hub for real-time communication between browsers.
using Microsoft.AspNetCore.SignalR;

namespace Real_Time_Chat.Hubs
{
    //Hub His job Send messages between users in real time.

//Client A
//   ↓
//SignalR Hub
//   ↓
//Client B
    public class ChatHub : Hub
    {
        //SendMessage This is a function called by the client(browser).

        public async Task SendMessage(string user, string message)
        {
            //All connected to the Hub  All users Send this  event to them  the name of event or ReceiveMessage
            // and we send user and message
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace VChatTiny.Services
{
    public class APIBroadcast
    {
        public static void StartUdpBroadcast(int port)
        {
            UdpClient udpClient = new UdpClient();
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, 5400);
            var broadcastMessage = new Models.APIBroadcastModel
            {
                ApiPort = port
            };
            string jsonString = System.Text.Json.JsonSerializer.Serialize(broadcastMessage);
            byte[] sendBytes = Encoding.Default.GetBytes(jsonString);

            while (true)
            {
                udpClient.Send(sendBytes, sendBytes.Length, endPoint);
                //Console.WriteLine("Message sent: This is UDP broadcast");
                Thread.Sleep(1000); // 每秒发送一次
            }
        }
    }
}

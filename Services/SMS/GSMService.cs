using RestSharp.Authenticators;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Net.Http;
using System.Security.Policy;
using Microsoft.Data.SqlClient.Server;
using System.Net;

namespace Services.SMS
{
    public class GSMService
    {
        public static async Task <HttpResponseMessage> GSMSendSMS(Entities.Basic.SMS.MessageSend messageSend)
        {
     
            string username = messageSend.MessageSend_GSMSender.UserName;
            string password = messageSend.MessageSend_GSMSender.Password;
            string getwayName = messageSend.MessageSend_GSMSender.GetwayName;
            string urlLink = messageSend.MessageSend_GSMSender.ApiUrl;
            string MethodName = messageSend.MessageSend_GSMSender.MethodName;
            //string phoneSender = messageSend.MessageSend_GSMSender.PhonSender;

            using (var httpClient = new HttpClient { BaseAddress = new Uri(urlLink) })
            {
                var sendData = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("username",username ),
                    new KeyValuePair<string, string>("password", password),
                    new KeyValuePair<string, string>("gateway", getwayName),
                    new KeyValuePair<string, string>("to", messageSend.PhoneNummber.Nummber),
                    new KeyValuePair<string, string>("message", messageSend.Message)
                };
                HttpContent content = new FormUrlEncodedContent(sendData);
                try
                {
                    return await httpClient.PostAsync(MethodName, content);
                }
                catch (Exception )
                {
                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                }
             
            }

             
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab5.Classes
{
    /// <summary>
    /// Represents a single email with sender, receiver, time and size.
    /// </summary>
    public class Mail
    {
        public DateTime Time { get; set; }
        public string SenderAddress { get; set; }
        public string ReceiverAddress { get; set; }
        public int Size { get; set; }

        public Mail(DateTime time, string senderAddress, string receiverAddress, int size)
        {
            Time = time;
            SenderAddress = senderAddress;
            ReceiverAddress = receiverAddress;
            Size = size;
        }
        public override string ToString()
        {
            return $"|{Time.ToString("HH:mm"), -15} | {SenderAddress, -25} | {ReceiverAddress, -25} | {Size, 10}|";
        }
    }
}
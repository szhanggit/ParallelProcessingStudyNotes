using System.Runtime.Serialization;

namespace ServerJob.Models
{
    [DataContract]
    public class RequestDto
    {
        [DataMember]
        public string BatchName { get; set; }
    }
}
using System.Runtime.Serialization;

namespace ServerJob.Models
{
    [DataContract]
    public class ResponseDto
    {
        [DataMember]
        public string ResponseCode { get; set; }
    }
}
using System.Runtime.Serialization;

namespace LongProcessingServer.Models
{
    [DataContract]
    public class RequestDto
    {
        /// <summary>
        /// Specfic the Code property is represents a client or merchant.
        /// </summary>
        [DataMember]
        public string ProviderType { get; set; }

        /// <summary>
        /// IdentityCode of client or merchant who need to be notified.
        /// </summary>
        [DataMember]
        public string ProviderCode { get; set; }
        [DataMember]
        public string TokenGUID { get; set; }
    }
}
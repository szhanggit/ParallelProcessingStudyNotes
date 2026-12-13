using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer
{
    public enum Status
    {
        Disabled = 0,
        Enabled = 1
    }

    /// <summary>
    /// MessageStatus
    /// </summary>
    public enum MessageStatus
    {
        Initialized = 1,
        Sending = 2,
        SentSuccess = 3,
        SentFailed = 4,
        ToBeResent = 5,
        Trashed = 6,
        Unknown = 7
    }

    /// <summary>
    /// ActionType
    /// </summary>
    public enum ActionType
    {
        Create = 1,
        Send = 2,
        Trash = 3,
        Resend = 4,
        ConsumerQuery = 5,
        QuerySP = 6,
        ResetToInit = 7, //for task
        UpdateToSuccess = 8,
        UpdateToPartlySuccess = 9,
        UpdateToFail = 10,
        RestoredTracking = 11,
        RestoredSending = 12
    }

    /// <summary>
    /// ActionResult
    /// </summary>
    public enum ActionResult
    {
        Failed = 1,
        Success = 2,
        PartlySuccess = 3,
        Unknown = 4
    }

    /// <summary>
    /// MessageType
    /// </summary>
    public enum MessageType
    {
        Email = 1,
        SMS = 2,
        LMS = 3,
        MMS = 4
    }

    /// <summary>
    /// TaskPriority
    /// </summary>
    public enum TaskPriority
    {
        High = 1,
        Normal = 2,
        Low = 3
    }

    /// <summary>
    /// TaskStatus
    /// </summary>
    public enum TaskStatus
    {
        Initialized = 1,
        Sending = 2,
        SentSuccess = 3,
        SentFailed = 4,
        SentPartlySuccess = 5,
        Trashed = 6,
        ToBeResentAll = 7,
        ToBeResentFail = 8,
        Unknown = 9,
        NotFound = 10
    }

    /// <summary>
    ///Exception Type for DistributionException
    /// </summary>
    public enum EVExceptionType
    {
        BusinessException = 1,
        SystemException = 2
    }

    public enum EmailBodyFormat
    {
        Text = 1,
        Html = 2
    }

    public enum MessageSupplier
    {
        SendinBlue = 1,
        Smexpress = 2,
        Solutionsinfini = 3
    }

    public enum NetCoreDLRStatus
    {
        Initialized = 1,
        Generated = 2,
        Fetched = 3,
        Unzipped = 4,
        Analyzed = 5,
        NoRecords = 6
    }

    public enum NetCoreErrorCodes
    {
        NoRecordfound = 130
    }

    public enum DLRType
    {
        Email = 1,
        SMS = 2
    }
}

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class SyndicationMessage
{
	private SyndicationStatus status;

	private string objectName;

	private string packageId;

	private string errorMessage;

	private SyndicationMessageType messageType;

	internal SyndicationMessageType MessageType
	{
		get
		{
			return messageType;
		}
		set
		{
			messageType = value;
		}
	}

	internal SyndicationStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	internal string ObjectName
	{
		get
		{
			return objectName;
		}
		set
		{
			objectName = value;
		}
	}

	internal string PackageId
	{
		get
		{
			return packageId;
		}
		set
		{
			packageId = value;
		}
	}

	internal string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			errorMessage = value;
		}
	}

	internal SyndicationMessage()
	{
	}
}

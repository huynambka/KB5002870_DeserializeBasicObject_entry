using System.Globalization;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPFilePostProcessorJobPayload : SPDocumentChangeProcessingWorkItemPayload
{
	internal string ForceReprocessExtensions { get; set; }

	internal bool ShouldIgnoreExistingCachedStream
	{
		get
		{
			if (string.IsNullOrEmpty(ForceReprocessExtensions))
			{
				if (SPFilePostProcessorJob.ForceSPFilePostProcessingIgnoreExistingStream)
				{
					return !base.IsFolder;
				}
				return false;
			}
			return true;
		}
	}

	public override string ToString()
	{
		return base.ToString() + string.Format(CultureInfo.InvariantCulture, "[ForceReprocessExtensions={0}]", new object[1] { ForceReprocessExtensions ?? string.Empty });
	}
}

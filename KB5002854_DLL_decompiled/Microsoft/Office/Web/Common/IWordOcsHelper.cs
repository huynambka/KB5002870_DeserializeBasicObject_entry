using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public interface IWordOcsHelper
{
	bool FileContainsActiveTrafficGuidOverride(string fileName, string folderName);

	bool ShouldSendMergeReplaysOnErrorDueToOcsGuidOverride(BaseDocument baseDoc);
}

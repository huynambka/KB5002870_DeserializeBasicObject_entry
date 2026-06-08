using System;
using System.Threading;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeWebPartWrapperContext : SPUserCodeExecutionContext
{
	internal string _pageUrl;

	internal bool _isAppWeb;

	internal int _currentCulture;

	internal int _currentUICulture;

	internal WorkerRequestData _workerRequestData;

	internal SPWebPartManagerData m_webPartManagerData;

	internal WebPartData WebPartData;

	internal SPUserCodeWebPartWrapperContext(string pageUrl, bool isAppWeb)
	{
		_pageUrl = pageUrl;
		_isAppWeb = isAppWeb;
		_currentCulture = Thread.CurrentThread.CurrentCulture.LCID;
		_currentUICulture = Thread.CurrentThread.CurrentUICulture.LCID;
	}
}

using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class WorkerRequestData
{
	internal string[] _serverVariableKeys;

	internal string[] _serverVariableValues;

	internal string[][] _unknownHeaders;

	internal string[] _knownHeaders;

	internal byte[] _inputStream;

	internal string _filePath;

	internal string _queryString;

	internal string _rawUrl;

	internal string _pathInfo;

	internal bool _haveSPContext;

	internal Guid _spContextListId;

	internal int _spContextItemId;

	internal bool _spContextIsDesignTime;
}

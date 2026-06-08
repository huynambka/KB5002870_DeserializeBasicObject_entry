using System;
using System.Configuration.Internal;
using System.IO;
using System.Text;
using System.Web.Configuration;
using System.Web.Configuration.Internal;
using System.Web.UI.Design;
using System.Xml;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal sealed class WebConfigHost : DelegatingConfigHost
{
	private string _appPath;

	private string _appSiteName;

	private string _appSiteID;

	private Stream _stream;

	private IFPACWebApplication _fpacWebApplication;

	private bool _readOnly;

	internal bool ReadOnly => _readOnly;

	public override void Init(IInternalConfigRoot configRoot, params object[] hostInitParams)
	{
		throw new InvalidOperationException("RemoteWebConfigurationHost.Init");
	}

	public override void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot configRoot, params object[] hostInitConfigurationParams)
	{
		_fpacWebApplication = (IFPACWebApplication)hostInitConfigurationParams[0];
		_readOnly = (bool)hostInitConfigurationParams[1];
		_appPath = "/VENUSWEBAPP";
		_appSiteName = "Default Web Site";
		_appSiteID = "1";
		string typeName = "System.Web.Configuration.WebConfigurationHost, " + typeof(WebConfigurationManager).Assembly.FullName;
		Type type = Type.GetType(typeName, throwOnError: true);
		base.Host = (IInternalConfigHost)Activator.CreateInstance(type, nonPublic: true);
		base.Host.Init(configRoot, false, null, null, _appPath, _appSiteName, _appSiteID);
		IProjectItem projectItem = new FolderProjectItem(null, _fpacWebApplication.RootProjectItem());
		string text = projectItem.AppRelativeUrl;
		if (text.StartsWith("~/"))
		{
			text = text.Remove(0, 1);
		}
		text = text.TrimEnd('/');
		string vpath = ((text.Length <= 0) ? _appPath : (_appPath + text));
		configPath = ((IInternalConfigWebHost)base.Host).GetConfigPathFromSiteIDAndVPath(_appSiteID, vpath);
		locationSubPath = null;
		locationConfigPath = null;
	}

	public override bool IsConfigRecordRequired(string configPath)
	{
		return true;
	}

	public override string GetStreamName(string configPath)
	{
		try
		{
			((IInternalConfigWebHost)base.Host).GetSiteIDAndVPathFromConfigPath(configPath, out var _, out var vpath);
			string result;
			if (vpath == null)
			{
				result = base.Host.GetStreamName(configPath);
			}
			else if (vpath.Length >= _appPath.Length)
			{
				string pszPath = ((vpath.Length != _appPath.Length) ? vpath.Substring(_appPath.Length) : "/");
				result = ((!_readOnly) ? _fpacWebApplication.GetConfigFile(pszPath, bIsWrite: true) : _fpacWebApplication.GetConfigFile(pszPath, bIsWrite: false));
			}
			else
			{
				result = null;
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	internal static Encoding GetEncoding(string xml)
	{
		using XmlReader xmlReader = XmlReader.Create(new StringReader(xml));
		Encoding result = Encoding.UTF8;
		if (xmlReader.Read() && xmlReader.NodeType == XmlNodeType.XmlDeclaration && xmlReader.MoveToAttribute("encoding"))
		{
			try
			{
				result = Encoding.GetEncoding(xmlReader.Value);
			}
			catch
			{
			}
		}
		return result;
	}

	public override Stream OpenStreamForRead(string streamName)
	{
		string text = null;
		try
		{
			text = ((!_readOnly) ? _fpacWebApplication.GetConfigContent(streamName, bIsWrite: true) : _fpacWebApplication.GetConfigContent(streamName, bIsWrite: false));
			if (text != null)
			{
				using MemoryStream memoryStream = new MemoryStream(text.Length);
				Encoding encoding = GetEncoding(text);
				using (StreamWriter streamWriter = new StreamWriter(memoryStream, encoding))
				{
					streamWriter.Write(text);
				}
				_stream = null;
				_stream = new MemoryStream(memoryStream.ToArray());
				return _stream;
			}
			_stream = base.Host.OpenStreamForRead(streamName);
		}
		catch
		{
			return null;
		}
		return _stream;
	}

	public override Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext)
	{
		try
		{
			return (Stream)(writeContext = new MemoryStream());
		}
		catch
		{
			return null;
		}
	}

	public override void WriteCompleted(string streamName, bool success, object writeContext)
	{
		try
		{
			if (_readOnly)
			{
				return;
			}
			if (!success)
			{
				throw new Exception("Cannot write to configuration file");
			}
			MemoryStream memoryStream = writeContext as MemoryStream;
			using MemoryStream stream = new MemoryStream(memoryStream.ToArray());
			using StreamReader streamReader = new StreamReader(stream);
			_fpacWebApplication.OnAfterConfigFileWrite(streamName, streamReader.ReadToEnd());
		}
		catch
		{
			throw;
		}
	}
}

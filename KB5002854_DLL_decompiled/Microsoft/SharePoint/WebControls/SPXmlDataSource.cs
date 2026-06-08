using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPXmlDataSource : BaseXmlDataSource, IDataSource, ICloneable
{
	private const string LastModifiedDateTimeString = "SPXmlDataSource_LastModifiedDateTime";

	private bool _autoSave;

	private DateTime _lastModified;

	private string _responseString;

	private static Guid s_killSwitch_UnsafeUrl = new Guid("73BC9C10-86A2-4614-8E36-D7521EB08E78");

	public string DataFile
	{
		get
		{
			return base.XmlDocPath;
		}
		set
		{
			try
			{
				Uri uri = new Uri(value);
				if (!uri.Scheme.Equals(Uri.UriSchemeHttps) && !uri.Scheme.Equals(Uri.UriSchemeHttp))
				{
					ULS.SendTraceTag(538019521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPXmlDataSource: Invalid datafile found: {0}", value);
					throw new NotSupportedException("Uri of datafile is not valid");
				}
			}
			catch (FormatException)
			{
				if (!Uri.IsWellFormedUriString(value, UriKind.Relative))
				{
					throw new NotSupportedException("Uri of datafile is not valid");
				}
			}
			base.XmlDocPath = value;
		}
	}

	public bool AutoSave
	{
		get
		{
			return _autoSave;
		}
		set
		{
			_autoSave = value;
		}
	}

	private DateTime PreviousLastModifiedDateTime
	{
		get
		{
			if (ViewState["SPXmlDataSource_LastModifiedDateTime"] == null)
			{
				return DateTime.MinValue;
			}
			return (DateTime)ViewState["SPXmlDataSource_LastModifiedDateTime"];
		}
		set
		{
			ViewState["SPXmlDataSource_LastModifiedDateTime"] = value;
		}
	}

	public SPXmlDataSource()
	{
		_autoSave = true;
	}

	object ICloneable.Clone()
	{
		SPXmlDataSource sPXmlDataSource = new SPXmlDataSource();
		sPXmlDataSource.CacheDuration = CacheDuration;
		sPXmlDataSource.ErrorCacheDuration = ErrorCacheDuration;
		sPXmlDataSource.CacheExpirationPolicy = CacheExpirationPolicy;
		sPXmlDataSource.CacheKeyDependency = CacheKeyDependency;
		sPXmlDataSource.EnableCaching = EnableCaching;
		sPXmlDataSource.XPath = base.XPath;
		foreach (Parameter dataFileParameter in base.DataFileParameters)
		{
			sPXmlDataSource.DataFileParameters.Add(dataFileParameter);
		}
		sPXmlDataSource.DataFile = DataFile;
		sPXmlDataSource.AutoSave = AutoSave;
		return sPXmlDataSource;
	}

	public void SaveDocument()
	{
		_ = string.Empty;
		string text = UseDataFileParameters();
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb != null)
		{
			try
			{
				SPFile sPFile = (SPKillSwitch.IsActivated(s_killSwitch_UnsafeUrl, "8/24/2016", "Don't allow encoded url input") ? contextWeb.GetFile(text) : contextWeb.GetFile(SPResourcePath.FromDecodedUrlUnsafe(text)));
				MemoryStream memoryStream = new MemoryStream();
				_xmlCachedDocument.Save(memoryStream);
				sPFile.SaveBinary(memoryStream.ToArray());
			}
			catch (Exception)
			{
			}
		}
		_responseString = null;
	}

	internal override bool CheckLastModifiedIsValid(string requestUrl, CachedXmlDocument cacheDoc)
	{
		_ = string.Empty;
		try
		{
			MainFetch(requestUrl);
			return cacheDoc.LastModifiedOfDoc == _lastModified;
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void MainFetch(string requestUrl)
	{
		if (_responseString == null || !EnableCaching)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (contextWeb != null)
			{
				contextWeb.Site.ValidateContextDomainCompatibility();
				contextWeb.GetFileAndModifiedDateLevelAsString(requestUrl, out var strFile, out var modifiedTime, out var _);
				_responseString = strFile;
				_lastModified = modifiedTime;
			}
		}
	}

	internal override DateTime GetLastModifiedTime()
	{
		return _lastModified;
	}

	internal void Update(IOrderedDictionary values, XmlNamespaceManager manager)
	{
		if (_xmlCachedDocument == null)
		{
			GetXmlDocument();
		}
		if (PreviousLastModifiedDateTime != GetLastModifiedTime())
		{
			throw new InvalidOperationException();
		}
		BaseXmlDataSource.UpdateOnXmlDocument(_xmlCachedDocument, values, manager);
		SaveDocument();
	}

	internal void Insert(IOrderedDictionary keys, XmlNamespaceManager manager)
	{
		if (_xmlCachedDocument == null)
		{
			GetXmlDocument();
		}
		BaseXmlDataSource.InsertOnXmlDocument(_xmlCachedDocument, keys, manager);
		SaveDocument();
	}

	internal void Delete(IOrderedDictionary keys, XmlNamespaceManager manager)
	{
		if (_xmlCachedDocument == null)
		{
			GetXmlDocument();
		}
		if (PreviousLastModifiedDateTime != GetLastModifiedTime())
		{
			throw new InvalidOperationException();
		}
		BaseXmlDataSource.DeleteOnXmlDocument(_xmlCachedDocument, keys, manager);
		SaveDocument();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		return new SPXmlHierarchicalDataSourceView(this, viewName);
	}

	protected override string FetchData(string requestUrl)
	{
		try
		{
			MainFetch(requestUrl);
			return _responseString;
		}
		catch (Exception)
		{
			_responseString = string.Empty;
		}
		return string.Empty;
	}

	protected override object SaveViewState()
	{
		PreviousLastModifiedDateTime = GetLastModifiedTime();
		return base.SaveViewState();
	}
}

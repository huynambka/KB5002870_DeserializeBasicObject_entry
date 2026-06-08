using System;
using System.Collections;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DocTransPage : LayoutsPageBase
{
	protected SPWebService m_WssService;

	protected InputFormCheckBox Notify;

	protected InputFormCheckBox SendCopy;

	private SPWeb _spWeb;

	private SPFile _spFile;

	private string _strFileName;

	private string _strFileLeaf;

	private Guid _tid = Guid.Empty;

	private bool fTidInitialized;

	private ArrayList _aldtToDo;

	private ArrayList _aldtDone;

	private ArrayList _alfileDone;

	private bool _allowSendCopy = true;

	private bool _allowSendCopySet;

	protected SPWeb Web
	{
		get
		{
			if (_spWeb == null)
			{
				_spWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			}
			return _spWeb;
		}
	}

	protected SPFile File
	{
		get
		{
			if (_spFile == null)
			{
				if (!SPKillSwitch.IsActivated(new Guid("68210354-5DF0-4FD5-BB4E-F5EBFF9F46D5"), "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					_spFile = Web.GetFile(SPResourcePath.FromDecodedUrl(strFileName));
				}
				else
				{
					_spFile = Web.GetFile(strFileName);
				}
			}
			return _spFile;
		}
	}

	protected string FileLeafWithExtension => File.Name;

	protected string FileLeafWithoutExtension
	{
		get
		{
			if (_strFileLeaf == null)
			{
				_strFileLeaf = Path.GetFileNameWithoutExtension(File.Name);
			}
			return _strFileLeaf;
		}
	}

	private string strFileName
	{
		get
		{
			if (_strFileName == null)
			{
				_strFileName = ((Page)this).Request.Params["FileName"];
				if (_strFileName == null)
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "FileName" }));
				}
			}
			return _strFileName;
		}
	}

	private Guid TID
	{
		get
		{
			if (!fTidInitialized)
			{
				try
				{
					_tid = new Guid(((Page)this).Request.Params["TID"]);
				}
				catch
				{
					_tid = Guid.Empty;
				}
				fTidInitialized = true;
			}
			return _tid;
		}
	}

	private ArrayList DocumentTransformers
	{
		get
		{
			EnsureDocumentTransformerLists();
			return _aldtToDo;
		}
	}

	private ArrayList CompletedDocumentTransformers
	{
		get
		{
			EnsureDocumentTransformerLists();
			return _aldtDone;
		}
	}

	private ArrayList TransformedFiles
	{
		get
		{
			EnsureDocumentTransformerLists();
			return _alfileDone;
		}
	}

	protected int CTransforms => DocumentTransformers.Count;

	protected int CTransformedFiles => TransformedFiles.Count;

	protected bool BrowserIsIE
	{
		get
		{
			if (((Page)this).Request.Browser.Win32)
			{
				return ((Page)this).Request.Browser.Browser.ToUpper().IndexOf("IE") > -1;
			}
			return false;
		}
	}

	protected bool ServerSupportsEmail => (SPPersistedObject)(object)Web.Site.WebApplication.OutboundMailServiceInstance != (SPPersistedObject)null;

	protected bool AllowSendCopy
	{
		get
		{
			if (!_allowSendCopySet)
			{
				_allowSendCopy = !File.IsIRMed;
				_allowSendCopySet = true;
			}
			return _allowSendCopy;
		}
	}

	protected bool WantTransformedFiles => CTransformedFiles > 0;

	protected bool WantFilesToTransform => CTransforms > 0;

	private SPDocumentConverter DocumentTransformer(int iTransformer)
	{
		object obj = DocumentTransformers[iTransformer];
		return (SPDocumentConverter)((obj is SPDocumentConverter) ? obj : null);
	}

	private SPDocumentConverter CompletedDocumentTransformer(int iTransformer)
	{
		object obj = CompletedDocumentTransformers[iTransformer];
		return (SPDocumentConverter)((obj is SPDocumentConverter) ? obj : null);
	}

	private SPFile TransformedFile(int iFile)
	{
		object obj = TransformedFiles[iFile];
		return (SPFile)((obj is SPFile) ? obj : null);
	}

	protected string DocTransformerName(int iName)
	{
		return ((SPPersistedObject)DocumentTransformer(iName)).DisplayName;
	}

	protected string DocTransformerId(int iId)
	{
		return DocumentTransformer(iId).ConverterId.ToString();
	}

	protected string DocTransformerSelected(int iTransformer)
	{
		if (DocumentTransformer(iTransformer).ConverterId == TID)
		{
			return "selected=\"selected\"";
		}
		return string.Empty;
	}

	protected string TransformedFileName(int iName)
	{
		return TransformedFile(iName).Name;
	}

	protected string TransformedFileUrl(int iUrl)
	{
		return Web.Url + "/" + TransformedFile(iUrl).Url;
	}

	protected string CompletedDocTransformerName(int iName)
	{
		return ((SPPersistedObject)CompletedDocumentTransformer(iName)).DisplayName;
	}

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)File.Item;
		if (((Control)(object)this).Page.IsPostBack && ((Page)this).Request.Params["OnOk"] == "1")
		{
			DoOnOk();
		}
		else if (ServerSupportsEmail)
		{
			if (!AllowSendCopy)
			{
				InputFormCheckBox sendCopy = SendCopy;
				bool enabled = (((CheckBox)(object)SendCopy).Checked = false);
				((WebControl)(object)sendCopy).Enabled = enabled;
			}
			if (!((Control)(object)this).Page.IsPostBack)
			{
				((CheckBox)(object)Notify).Checked = ((WebControl)(object)Notify).Enabled;
			}
		}
		else
		{
			InputFormCheckBox sendCopy2 = SendCopy;
			bool enabled2 = (((CheckBox)(object)SendCopy).Checked = false);
			((WebControl)(object)sendCopy2).Enabled = enabled2;
			InputFormCheckBox notify = Notify;
			bool enabled3 = (((CheckBox)(object)Notify).Checked = false);
			((WebControl)(object)notify).Enabled = enabled3;
		}
	}

	protected virtual void DoOnOk()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		ValidateAndSetErrorStrings();
		if (!((Page)this).IsValid)
		{
			return;
		}
		string text = null;
		if (((CheckBox)(object)Notify).Checked)
		{
			SPUser currentUser = CUtil.GetCurrentUser((Page)(object)this, Web);
			text = currentUser.Email;
		}
		Guid empty = Guid.Empty;
		for (int i = 0; i < CTransforms; i++)
		{
			string text2 = ((Page)this).Request.Params["FileName" + i];
			string g = ((Page)this).Request.Params["DTPicker" + i];
			Guid guid = new Guid(g);
			if (!(text2 == string.Empty) && !(guid == Guid.Empty))
			{
				File.Convert(guid, text2, string.Empty, string.Empty, string.Empty, (byte)1, text, ((CheckBox)(object)SendCopy).Checked, false, ref empty);
			}
		}
		SPUtility.Redirect(string.Empty, (SPRedirectFlags)16, ((Control)(object)this).Context);
	}

	protected void ValidateAndSetErrorStrings()
	{
		((Page)(object)this).Validate();
	}

	private void EnsureDocumentTransformerLists()
	{
		if (_aldtToDo != null && _aldtDone != null && _alfileDone != null)
		{
			return;
		}
		_aldtToDo = new ArrayList();
		_aldtDone = new ArrayList();
		_alfileDone = new ArrayList();
		if (TID != Guid.Empty)
		{
			SPDocumentConverter converter = Web.Site.WebApplication.DocumentConverters.GetConverter(TID);
			if ((SPPersistedObject)(object)converter != (SPPersistedObject)null)
			{
				converter.LanguageCulture = Web.LanguageCulture;
				SPFile convertedFile = File.GetConvertedFile(TID);
				if (convertedFile != null)
				{
					_aldtDone.Add(converter);
					_alfileDone.Add(convertedFile);
					return;
				}
			}
		}
		ArrayList arrayList = Web.Site.WebApplication.DocumentConverters.SortedList(strFileName.ToLower(), true);
		foreach (object item in arrayList)
		{
			SPDocumentConverter val = (SPDocumentConverter)((item is SPDocumentConverter) ? item : null);
			if (!(val.ConverterUIPage != SPDocumentConverter.DefaultTransformUIPage))
			{
				val.LanguageCulture = Web.LanguageCulture;
				SPFile convertedFile2 = File.GetConvertedFile(val.ConverterId);
				if (convertedFile2 == null)
				{
					_aldtToDo.Add(val);
				}
				else if (TID == Guid.Empty || TID == val.ConverterId)
				{
					_aldtDone.Add(val);
					_alfileDone.Add(convertedFile2);
				}
			}
		}
	}
}

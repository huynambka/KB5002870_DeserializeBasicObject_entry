using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class DWSCreatePage : DWSBasePage
{
	internal const int cCharsMaxWebUrl = 236;

	internal const int cCharsMaxWebName = 128;

	internal const int cTrySubWeb = 10000;

	internal const int cCharsMakeUnique = 6;

	protected Label lblCreateDWSDescription;

	protected Label lblCreateDWSName;

	protected Label lblCreateDWSLocation;

	protected Label lblCreateDWSConfirmation;

	protected Button CreateWorkspace;

	internal string strWebName = "";

	internal string strFileName = "";

	internal string MakeSubwebNameLegal(SPWeb spWeb, string strSubWeb)
	{
		string text = "";
		int num = 236 - spWeb.Url.Length;
		if (num > 128)
		{
			num = 128;
		}
		strSubWeb = strSubWeb.Trim();
		int length = strSubWeb.Length;
		if (strSubWeb.Length > num - 6)
		{
			strSubWeb = strSubWeb.Substring(0, num - 6);
			length = strSubWeb.Length;
		}
		int i;
		for (i = 0; i < length; i++)
		{
			char c = strSubWeb[i];
			if (!SPUrlUtility.IsLegalCharInUrl(c) || c == '+' || c == '.')
			{
				c = '_';
			}
			text += c;
		}
		length = text.Length;
		for (i = 0; i < length && (text[i] == '_' || text[i] == ' '); i++)
		{
		}
		if (i > 0)
		{
			text = text.Substring(i);
		}
		return text.Trim();
	}

	internal void AvoidInUseUrl(SPWeb spWeb, string strSubWeb, string strInUse, ref bool fExists, ref bool[] fExistsExt)
	{
		if (SPUtilityInternal.StsCompareStrings(strInUse, strSubWeb))
		{
			fExists = true;
		}
		else
		{
			if (!SPUtilityInternal.StsStartsWith(strInUse, strSubWeb))
			{
				return;
			}
			string text = strInUse.Substring(strSubWeb.Length);
			if (text.Length >= 3 && text.StartsWith("(") && text.EndsWith(")"))
			{
				text = text.Substring(1, text.Length - 2);
				int num = Convert.ToInt32(text);
				if (num >= 1 && num < 10000)
				{
					fExistsExt[num] = true;
				}
			}
		}
	}

	internal string MakeSubwebUnique(SPWeb spWeb, string strSubWeb)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		try
		{
			bool[] fExistsExt = new bool[10000];
			strSubWeb = MakeSubwebNameLegal(spWeb, strSubWeb);
			if (strSubWeb == "")
			{
				return Guid.NewGuid().ToString();
			}
			spWeb.Lists.IncludeRootFolder = true;
			bool fExists = false;
			for (int i = 0; i < 10000; i++)
			{
				fExistsExt[i] = false;
			}
			string[] names = spWeb.Webs.Names;
			for (int j = 0; j < names.Length; j++)
			{
				AvoidInUseUrl(spWeb, strSubWeb, names[j], ref fExists, ref fExistsExt);
			}
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				foreach (SPList item in (SPBaseCollection)spWeb.Lists)
				{
					SPList val2 = item;
					try
					{
						AvoidInUseUrl(spWeb, strSubWeb, val2.RootFolder.Url, ref fExists, ref fExistsExt);
					}
					catch
					{
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (!fExists)
			{
				return strSubWeb;
			}
			for (int i = 1; i < 10000; i++)
			{
				if (!fExistsExt[i])
				{
					return strSubWeb + "(" + Convert.ToString(i) + ")";
				}
			}
		}
		catch
		{
		}
		return Guid.NewGuid().ToString();
	}

	internal void EnsureWebName()
	{
		CUtil.CleanListIDFromContext();
		if (strWebName == "")
		{
			int num = File.Name.LastIndexOf('.');
			if (num > 0)
			{
				strFileName = File.Name.Substring(0, num);
			}
			else
			{
				strFileName = File.Name;
			}
			strWebName = MakeSubwebUnique(Web, strFileName);
		}
	}

	private void Page_Load(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			EnsureInfo();
			EnsureWebName();
			lblCreateDWSName.Text = "";
			lblCreateDWSLocation.Text = "";
			lblCreateDWSConfirmation.Text = "";
			if (Web.WebTemplateId == 1 && Web.Configuration == 2)
			{
				lblCreateDWSDescription.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateDwsAlreadyInDws", new object[0]));
				CreateWorkspace.Enabled = false;
				return;
			}
			lblCreateDWSDescription.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateDwsDescription", new object[0]));
			lblCreateDWSName.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateDwsName", new object[1] { strWebName }));
			lblCreateDWSLocation.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateDwsLocation", new object[1] { Web.Url }));
			lblCreateDWSConfirmation.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateDwsConfirmation", new object[0]));
		}
	}

	public void Ok_Click(object sender, EventArgs e)
	{
		DoCreateDWS();
	}

	private void DoCreateDWS()
	{
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Invalid comparison between Unknown and I4
		SPWeb val = null;
		try
		{
			EnsureInfo();
			EnsureWebName();
			val = Web.Webs.Add(strWebName, strFileName, "", Web.Language, "STS#2", true, false);
			val.Lists.IncludeRootFolder = true;
			SPList val2 = null;
			foreach (SPList item in (SPBaseCollection)val.Lists)
			{
				SPList val3 = item;
				if ((int)val3.BaseTemplate == 101)
				{
					val2 = val3;
					break;
				}
			}
			Stream stream = File.OpenBinaryStream();
			string url = val2.RootFolder.Url;
			SPFile fileTo = val.Files.Add(url + "/" + File.Name, stream);
			stream.Close();
			CopyWebParts(File, fileTo, val);
			SPListItem val4 = val2.Items[0];
			((SPItem)val4)["_SourceUrl"] = Web.Url + "/" + File.Url;
			((SPItem)val4)["_SharedFileIndex"] = "";
			((SPItem)val4).Update();
			try
			{
				SPList val5 = null;
				foreach (SPList item2 in (SPBaseCollection)val.Lists)
				{
					SPList val6 = item2;
					if ((int)val6.BaseTemplate == 104)
					{
						val5 = val6;
						break;
					}
				}
				if (val5 != null && val5.ItemCount == 1)
				{
					SPListItem val7 = val5.Items[0];
					string text = SPResource.GetString("DwsDefaultAnnouncementTitle", new object[1] { val.Title });
					string text2 = SPResource.GetString("DwsDefaultAnnouncementBody", new object[0]);
					((SPItem)val7)["Title"] = text;
					((SPItem)val7)["Body"] = text2;
					((SPItem)val7).Update();
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			if (val != null)
			{
				try
				{
					val.Delete();
					val = null;
				}
				catch
				{
				}
			}
			throw new SPException(ex.Message);
		}
		SPUtility.Redirect(val.Url, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}
}

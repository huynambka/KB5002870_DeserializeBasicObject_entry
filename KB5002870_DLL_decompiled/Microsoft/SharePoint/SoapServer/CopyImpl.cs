using System;
using System.Collections;
using System.Globalization;
using System.Web;
using System.Web.Services;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class CopyImpl : SPBaseImpl, ICopy
{
	internal const int TP_E_COPY_TARGET_INVALID = -2130575221;

	internal const int TP_E_COPY_TARGET_MWS = -2130575198;

	internal const int TP_E_COPY_SOURCE_INVALID = -2130575220;

	internal const int TP_E_INVALIDURLVALUE = -2130575328;

	internal const int TP_E_COPY_DESTINATION_CHECKED_OUT = -2130575216;

	public CopyImpl(WebService webService)
		: base(webService)
	{
	}

	public uint CopyIntoItemsLocal(string SourceUrl, DestinationUrlCollection DestinationUrls, out CopyResultCollection Results)
	{
		//IL_006a: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		EnsureUserAuthentication();
		Results = new CopyResultCollection();
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, SourceUrl))
		{
			return 0u;
		}
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			foreach (string DestinationUrl in DestinationUrls)
			{
				CopyResult copyResult = new CopyResult();
				copyResult.DestinationUrl = DestinationUrl;
				copyResult.ErrorCode = CopyErrorCode.Success;
				copyResult.ErrorMessage = null;
				try
				{
					SPListItem.Copy(SourceUrl, SPHttpUtility.UrlPathDecode(DestinationUrl, false));
				}
				catch (SPException ex)
				{
					SPException e = ex;
					FillCopyResultFromSPException(copyResult, e);
				}
				catch (Exception e2)
				{
					FillCopyResultFromException(copyResult, e2);
				}
				finally
				{
					Results.Add(copyResult);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint CopyIntoItems(string SourceUrl, DestinationUrlCollection DestinationUrls, FieldInformationCollection Fields, byte[] Stream, out CopyResultCollection Results)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_00ec: Expected O, but got Unknown
		EnsureUserAuthentication();
		Results = new CopyResultCollection();
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			foreach (string DestinationUrl in DestinationUrls)
			{
				CopyResult copyResult = new CopyResult();
				copyResult.DestinationUrl = DestinationUrl;
				copyResult.ErrorCode = CopyErrorCode.Success;
				copyResult.ErrorMessage = null;
				try
				{
					if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, DestinationUrl))
					{
						copyResult.ErrorCode = CopyErrorCode.DestinationInvalid;
						copyResult.ErrorMessage = SPResource.GetString("NoCrossDomainCopyOperations", new object[0]);
						continue;
					}
					Hashtable hashtable = new Hashtable();
					foreach (FieldInformation Field in Fields)
					{
						SPCopyFieldInformation val2 = ConvertFieldInfo(Field);
						try
						{
							hashtable.Add(val2.DisplayName, val2);
						}
						catch (ArgumentException)
						{
						}
					}
					SPListItem.Copy(SourceUrl, SPHttpUtility.UrlPathDecode(DestinationUrl, false), hashtable, Stream);
				}
				catch (SPException ex2)
				{
					SPException e = ex2;
					FillCopyResultFromSPException(copyResult, e);
				}
				catch (Exception e2)
				{
					FillCopyResultFromException(copyResult, e2);
				}
				finally
				{
					Results.Add(copyResult);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	private void FillCopyResultFromSPException(CopyResult cr, SPException e)
	{
		cr.ErrorMessage = ((Exception)(object)e).Message;
		if (e.ErrorCode == -2130575220)
		{
			cr.ErrorCode = CopyErrorCode.SourceInvalid;
		}
		else if (e.ErrorCode == -2130575221)
		{
			cr.ErrorCode = CopyErrorCode.DestinationInvalid;
		}
		else if (e.ErrorCode == -2130575198)
		{
			cr.ErrorCode = CopyErrorCode.DestinationMWS;
		}
		else if (e.ErrorCode == -2130575328)
		{
			cr.ErrorCode = CopyErrorCode.InvalidUrl;
		}
		else if (e.ErrorCode == -2130575216)
		{
			cr.ErrorCode = CopyErrorCode.DestinationCheckedOut;
		}
		else
		{
			cr.ErrorCode = CopyErrorCode.Unknown;
		}
	}

	private void FillCopyResultFromException(CopyResult cr, Exception e)
	{
		cr.ErrorCode = CopyErrorCode.Unknown;
		cr.ErrorMessage = e.Message;
	}

	public uint GetItem(string Url, out FieldInformationCollection Fields, out byte[] Stream)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		EnsureUserAuthenticationIfAnonymousDisallowed();
		Fields = null;
		Stream = null;
		SPListItem val = null;
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, Url))
		{
			return 0u;
		}
		try
		{
			SPSite val2 = new SPSite(Url);
			if (val2 == null)
			{
				return 0u;
			}
			SPWeb val3 = val2.OpenWeb();
			if (val3 == null)
			{
				return 0u;
			}
			SPFile file = val3.GetFile(Url);
			if (file == null || !file.Exists)
			{
				CleanUpWebAndSite(val2, val3);
				return 0u;
			}
			val = file.Item;
		}
		catch (Exception)
		{
		}
		if (val == null)
		{
			return 0u;
		}
		GetFieldInfoAndStreamFromItem(val, out Fields, out Stream);
		CleanUpWebAndSite(val.ParentList.ParentWeb.Site, val.ParentList.ParentWeb);
		return 0u;
	}

	private void GetFieldInfoAndStreamFromItem(SPListItem item, out FieldInformationCollection fic, out byte[] stream)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		fic = new FieldInformationCollection();
		stream = null;
		foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
		{
			SPField val = item2;
			SPCopyFieldInformation val2 = new SPCopyFieldInformation();
			val2.DisplayName = val.Title;
			val2.InternalName = val.InternalName;
			val2.Id = val.Id;
			val2.Value = ((SPItem)item)[val.InternalName];
			val2.Type = ((SPItem)item).Fields.GetFieldByInternalName(val.InternalName).Type;
			if ((int)val.Type == 20)
			{
				val2.Value = SPCopy.ConvertUserFieldForCopy(val2, item.Web);
			}
			fic.Add(ConvertFieldInfo(val2));
		}
		if (item.File != null && item.File.Exists)
		{
			stream = item.File.OpenBinary();
		}
	}

	private void CleanUpWebAndSite(SPSite site, SPWeb web)
	{
		if (web != null)
		{
			web.Close();
		}
		if (site != null)
		{
			site.Close();
		}
	}

	internal void EnsureUserAuthentication()
	{
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		SPUtility.EnsureAuthentication(web);
	}

	private FieldInformation ConvertFieldInfo(SPCopyFieldInformation spFi)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected I4, but got Unknown
		FieldInformation fieldInformation = new FieldInformation();
		fieldInformation.DisplayName = spFi.DisplayName;
		fieldInformation.InternalName = spFi.InternalName;
		fieldInformation.Id = spFi.Id;
		fieldInformation.Value = null;
		if (spFi.Value != null)
		{
			fieldInformation.Value = spFi.Value.ToString();
		}
		SPFieldType type = spFi.Type;
		switch ((int)type)
		{
		case 0:
			fieldInformation.Type = FieldType.Invalid;
			break;
		case 1:
			fieldInformation.Type = FieldType.Integer;
			if (spFi.Value != null)
			{
				try
				{
					fieldInformation.Value = ((int)spFi.Value).ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			break;
		case 2:
			fieldInformation.Type = FieldType.Text;
			break;
		case 3:
			fieldInformation.Type = FieldType.Note;
			break;
		case 4:
			fieldInformation.Type = FieldType.DateTime;
			if (spFi.Value != null)
			{
				try
				{
					fieldInformation.Value = ((DateTime)spFi.Value).ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			break;
		case 5:
			fieldInformation.Type = FieldType.Counter;
			if (spFi.Value != null)
			{
				try
				{
					fieldInformation.Value = ((int)spFi.Value).ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			break;
		case 6:
			fieldInformation.Type = FieldType.Choice;
			break;
		case 7:
			fieldInformation.Type = FieldType.Lookup;
			break;
		case 8:
			fieldInformation.Type = FieldType.Boolean;
			if (spFi.Value != null)
			{
				try
				{
					fieldInformation.Value = ((bool)spFi.Value).ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			break;
		case 9:
			fieldInformation.Type = FieldType.Number;
			if (spFi.Value != null)
			{
				try
				{
					fieldInformation.Value = ((double)spFi.Value).ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			break;
		case 10:
			fieldInformation.Type = FieldType.Currency;
			if (spFi.Value != null)
			{
				try
				{
					fieldInformation.Value = ((double)spFi.Value).ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			break;
		case 11:
			fieldInformation.Type = FieldType.URL;
			break;
		case 12:
			fieldInformation.Type = FieldType.Computed;
			break;
		case 13:
			fieldInformation.Type = FieldType.Threading;
			break;
		case 14:
			fieldInformation.Type = FieldType.Guid;
			break;
		case 15:
			fieldInformation.Type = FieldType.MultiChoice;
			break;
		case 17:
			fieldInformation.Type = FieldType.Calculated;
			break;
		case 18:
			fieldInformation.Type = FieldType.File;
			break;
		case 19:
			fieldInformation.Type = FieldType.Attachments;
			break;
		case 20:
			fieldInformation.Type = FieldType.User;
			break;
		case 21:
			fieldInformation.Type = FieldType.Recurrence;
			break;
		case 22:
			fieldInformation.Type = FieldType.CrossProjectLink;
			break;
		case 23:
			fieldInformation.Type = FieldType.ModStat;
			break;
		case 29:
			fieldInformation.Type = FieldType.AllDayEvent;
			break;
		case 31:
			fieldInformation.Type = FieldType.Geolocation;
			break;
		case 25:
			fieldInformation.Type = FieldType.Text;
			break;
		default:
			fieldInformation.Type = FieldType.Error;
			break;
		}
		return fieldInformation;
	}

	private SPCopyFieldInformation ConvertFieldInfo(FieldInformation fi)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPCopyFieldInformation val = new SPCopyFieldInformation();
		val.DisplayName = fi.DisplayName;
		val.InternalName = fi.InternalName;
		val.Id = fi.Id;
		val.Value = null;
		switch (fi.Type)
		{
		case FieldType.Invalid:
			val.Type = (SPFieldType)0;
			val.Value = fi.Value;
			break;
		case FieldType.Integer:
			val.Type = (SPFieldType)1;
			val.Value = ((fi.Value == null) ? null : ((object)Convert.ToInt32(fi.Value, CultureInfo.InvariantCulture)));
			break;
		case FieldType.Text:
			val.Type = (SPFieldType)2;
			val.Value = fi.Value;
			break;
		case FieldType.Note:
			val.Type = (SPFieldType)3;
			val.Value = fi.Value;
			break;
		case FieldType.DateTime:
			val.Type = (SPFieldType)4;
			val.Value = ((fi.Value == null) ? null : ((object)Convert.ToDateTime(fi.Value, CultureInfo.InvariantCulture)));
			break;
		case FieldType.Counter:
			val.Type = (SPFieldType)5;
			val.Value = ((fi.Value == null) ? null : ((object)Convert.ToInt32(fi.Value, CultureInfo.InvariantCulture)));
			break;
		case FieldType.Choice:
			val.Type = (SPFieldType)6;
			val.Value = fi.Value;
			break;
		case FieldType.Lookup:
			val.Type = (SPFieldType)7;
			val.Value = fi.Value;
			break;
		case FieldType.Boolean:
			val.Type = (SPFieldType)8;
			val.Value = ((fi.Value == null) ? null : ((object)Convert.ToBoolean(fi.Value, CultureInfo.InvariantCulture)));
			break;
		case FieldType.Number:
			val.Type = (SPFieldType)9;
			val.Value = ((fi.Value == null) ? null : ((object)Convert.ToDouble(fi.Value, CultureInfo.InvariantCulture)));
			break;
		case FieldType.Currency:
			val.Type = (SPFieldType)10;
			val.Value = ((fi.Value == null) ? null : ((object)Convert.ToDouble(fi.Value, CultureInfo.InvariantCulture)));
			break;
		case FieldType.URL:
			val.Type = (SPFieldType)11;
			val.Value = fi.Value;
			break;
		case FieldType.Computed:
			val.Type = (SPFieldType)12;
			val.Value = fi.Value;
			break;
		case FieldType.Threading:
			val.Type = (SPFieldType)13;
			val.Value = fi.Value;
			break;
		case FieldType.Guid:
			val.Type = (SPFieldType)14;
			val.Value = fi.Value;
			break;
		case FieldType.MultiChoice:
			val.Type = (SPFieldType)15;
			val.Value = fi.Value;
			break;
		case FieldType.Calculated:
			val.Type = (SPFieldType)17;
			val.Value = fi.Value;
			break;
		case FieldType.File:
			val.Type = (SPFieldType)18;
			break;
		case FieldType.Attachments:
			val.Type = (SPFieldType)19;
			break;
		case FieldType.User:
			val.Type = (SPFieldType)20;
			val.Value = fi.Value;
			break;
		case FieldType.Recurrence:
			val.Type = (SPFieldType)21;
			val.Value = fi.Value;
			break;
		case FieldType.CrossProjectLink:
			val.Type = (SPFieldType)22;
			break;
		case FieldType.ModStat:
			val.Type = (SPFieldType)23;
			val.Value = fi.Value;
			break;
		case FieldType.AllDayEvent:
			val.Type = (SPFieldType)29;
			val.Value = fi.Value;
			break;
		case FieldType.Geolocation:
			val.Type = (SPFieldType)31;
			val.Value = fi.Value;
			break;
		default:
			val.Type = (SPFieldType)24;
			break;
		}
		return val;
	}
}

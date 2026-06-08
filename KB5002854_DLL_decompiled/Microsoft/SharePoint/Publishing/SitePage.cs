using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Parser.Html;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePage", ServerTypeId = "{F03BA8FB-D55E-4745-8EB1-D6ADE479311B}", DeleteMethodClientName = "Delete", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SitePage : SitePageMetadata
{
	internal const int TP_E_INVALIDURLVALUE = -2130575328;

	internal const int TP_E_OVERQUOTA = -2130575282;

	private const string PageNotCheckedOut = "Page is either not checked out or it is checked out by someone else, URL: {0}";

	private const string InvalidBannerImageUrl = "Page Has Invalid Banner URL, Page URL: {0}";

	private string canvasContent1Json;

	private string layoutContentJson;

	private static Guid guidUseSPResourcePath = new Guid("{E2088DFA-BC34-42DB-BA36-42961B09CE3B}");

	private static readonly List<string> excludedFields = new List<string> { "Title", "FileLeafRef" };

	[ClientCallable(IsBeta = true)]
	internal string CanvasContent1
	{
		get
		{
			if (canvasContent1Json != null)
			{
				return canvasContent1Json;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.get_CanvasContent1", TaggingUtilities.ReserveTag(20517703u), TaggingUtilities.ReserveTag(20517704u), TaggingUtilities.ReserveTag(20517705u), (SPLogType)0);
			string text = GetFieldByName("CanvasContent1") as string;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport) && !string.IsNullOrEmpty(text))
			{
				try
				{
					canvasContent1Json = ContentSerializer.ToJson(text);
					sPReliabilityMonitor.Success();
					return canvasContent1Json;
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517706u), ex);
					throw;
				}
			}
			sPReliabilityMonitor.Success();
			return text;
		}
		set
		{
			ThrowIfReadOnly();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.set_CanvasContent1", TaggingUtilities.ReserveTag(20517707u), TaggingUtilities.ReserveTag(20517708u), TaggingUtilities.ReserveTag(20517709u), (SPLogType)0);
			string text = null;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport) && !string.IsNullOrEmpty(value))
			{
				try
				{
					text = ContentSerializer.ToHtml(value);
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517710u), ex);
					throw;
				}
			}
			else
			{
				text = value;
			}
			string text2 = ((SPItem)base.ListItem)["CanvasContent1"] as string;
			if (text2 != text)
			{
				updateNeeded = true;
				base.Description = ExtractDescription(text);
				((SPItem)base.ListItem)["CanvasContent1"] = text;
			}
			sPReliabilityMonitor.Success();
		}
	}

	[ClientCallable(IsBeta = true)]
	internal string LayoutWebpartsContent
	{
		get
		{
			if (!((SPItem)base.ListItem).Fields.ContainsField("LayoutWebpartsContent"))
			{
				return string.Empty;
			}
			if (layoutContentJson != null)
			{
				return layoutContentJson;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.get_LayoutWebpartsContent", TaggingUtilities.ReserveTag(21083856u), TaggingUtilities.ReserveTag(21083857u), TaggingUtilities.ReserveTag(21083858u), (SPLogType)0);
			string text = GetFieldByName("LayoutWebpartsContent") as string;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					layoutContentJson = ContentSerializer.ToJson(text);
					sPReliabilityMonitor.Success();
					return layoutContentJson;
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21083859u), ex);
					throw;
				}
			}
			sPReliabilityMonitor.Success();
			return text;
		}
		set
		{
			ThrowIfReadOnly();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.set_LayoutWebpartsContent", TaggingUtilities.ReserveTag(21083860u), TaggingUtilities.ReserveTag(21083861u), TaggingUtilities.ReserveTag(21083862u), (SPLogType)0);
			if (!((SPItem)base.ListItem).Fields.ContainsField("LayoutWebpartsContent"))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21083863u), "The item doesn't contain LayoutWebpartsContent Field, likely the upgrader hasn't been run yet");
				return;
			}
			string text = null;
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					text = ContentSerializer.ToHtml(value);
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21083864u), ex);
					throw;
				}
			}
			else
			{
				text = value;
			}
			string text2 = ((SPItem)base.ListItem)["LayoutWebpartsContent"] as string;
			if (text2 != text)
			{
				updateNeeded = true;
				((SPItem)base.ListItem)["LayoutWebpartsContent"] = text;
			}
			sPReliabilityMonitor.Success();
		}
	}

	[ClientCallable(IsBeta = true)]
	internal string AlternativeUrlMap
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.get_AlternativeUrlMap", TaggingUtilities.ReserveTag(20735943u), TaggingUtilities.ReserveTag(20735944u), TaggingUtilities.ReserveTag(20735945u), (SPLogType)0);
			try
			{
				SitePageAlternativeUrlMap val = new SitePageAlternativeUrlMap();
				val.AddJson(LayoutWebpartsContent);
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport))
				{
					val.AddJson(CanvasContent1);
				}
				else
				{
					string text = GetFieldByName("CanvasContent1") as string;
					val.AddHtml(text);
				}
				string result = JsonConvert.SerializeObject((object)val.Map);
				sPReliabilityMonitor.Success();
				return result;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20735946u), ex);
				throw;
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal string CanvasJson1
	{
		get
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Expected O, but got Unknown
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.get_CanvasJson1", TaggingUtilities.ReserveTag(19985609u), TaggingUtilities.ReserveTag(19985610u), TaggingUtilities.ReserveTag(19985611u), (SPLogType)0);
			SPMonitoredScope val = new SPMonitoredScope("SitePage.get_CanvasJson1.Counter", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
			try
			{
				string result = (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport) ? CanvasContent1 : ContentSerializer.ToJson(CanvasContent1));
				sPReliabilityMonitor.Success();
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19985612u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception in SitePage.get_CanvasJson1.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19985613u), ex);
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		set
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected O, but got Unknown
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.set_CanvasJson1", TaggingUtilities.ReserveTag(19985614u), TaggingUtilities.ReserveTag(19985615u), TaggingUtilities.ReserveTag(19985616u), (SPLogType)0);
			SPMonitoredScope val = new SPMonitoredScope("SitePage.set_CanvasJson1.Counter", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
			try
			{
				CanvasContent1 = (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport) ? value : ContentSerializer.ToHtml(value));
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19985617u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception in SitePage.set_CanvasJson1.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19985618u), ex);
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal SitePage(SPListItem sourceListItem)
		: base(sourceListItem)
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal void Delete()
	{
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244625u) : TaggingUtilities.ReserveTag(18617111u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244626u) : TaggingUtilities.ReserveTag(18617112u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244627u) : TaggingUtilities.ReserveTag(18617113u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.Delete", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			((SPItem)base.ListItem).Delete();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18617114u, ULSCat.msoulscat_CMS_Publishing, ex, "Error while deleting SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617115u), ex);
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool CheckOut()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244628u) : TaggingUtilities.ReserveTag(18617116u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244629u) : TaggingUtilities.ReserveTag(18617117u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244630u) : TaggingUtilities.ReserveTag(18617118u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.CheckOut", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool flag2 = false;
		try
		{
			SPListItem val = base.ListItem;
			if ((int)val.File.CheckOutType == 2)
			{
				val.File.CheckOut();
				flag2 = true;
			}
			else
			{
				if (((SPMember)val.File.CheckedOutByUser).ID != ((SPMember)SPContext.Current.Web.CurrentUser).ID)
				{
					ClientServiceException ex = new ClientServiceException();
					ex.ErrorInformation = new ErrorInformation
					{
						HttpStatusCode = HttpStatusCode.Conflict,
						Message = string.Format(Resources.GetString("PageCheckedOutByAnotherUser"), ((SPPrincipal)val.File.CheckedOutByUser).Name)
					};
					throw ex;
				}
				flag2 = true;
			}
			sPReliabilityMonitor.Success();
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(19138505u, ULSCat.msoulscat_CMS_Publishing, ex2, "Page is either not checked out or it is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19138506u), $"Page is either not checked out or it is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(18617119u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while checking out SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617120u), ex3);
			throw;
		}
		return flag2;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SitePage DiscardPage()
	{
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(21065951u) : TaggingUtilities.ReserveTag(21065952u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(21065953u) : TaggingUtilities.ReserveTag(21065954u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(21065955u) : TaggingUtilities.ReserveTag(21065984u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.DiscardPage", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			if (base.ListItem != null && base.ListItem.File != null)
			{
				if (base.IsPageCheckedOutToCurrentUser)
				{
					SPList val = null;
					val = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
					base.ListItem.File.UndoCheckOut();
					SPListItem itemById = val.GetItemById(base.Id);
					SitePage result = new SitePage(itemById);
					sPReliabilityMonitor.Success();
					return result;
				}
				ClientServiceException ex = new ClientServiceException();
				ex.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.Conflict,
					Message = Resources.GetString("PageIsNotCheckedOut")
				};
				throw ex;
			}
			throw new NullReferenceException("List Item is null and/or file is null");
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(21065985u, ULSCat.msoulscat_CMS_Publishing, ex2, "Page is either not checked out or it is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21065986u), $"Page is either not checked out or it is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(21065987u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while Discarding check-out on SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21065988u), ex3);
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SitePage CheckoutPage()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244631u) : TaggingUtilities.ReserveTag(19415900u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244632u) : TaggingUtilities.ReserveTag(19415901u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244633u) : TaggingUtilities.ReserveTag(19415902u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.CheckOut", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool flag2 = false;
		try
		{
			SPListItem val = base.ListItem;
			if ((int)val.File.CheckOutType == 2)
			{
				val.File.CheckOut();
				flag2 = true;
			}
			else
			{
				if (((SPMember)val.File.CheckedOutByUser).ID != ((SPMember)SPContext.Current.Web.CurrentUser).ID)
				{
					ClientServiceException ex = new ClientServiceException();
					ex.ErrorInformation = new ErrorInformation
					{
						HttpStatusCode = HttpStatusCode.Conflict,
						Message = string.Format(Resources.GetString("PageCheckedOutByAnotherUser"), ((SPPrincipal)val.File.CheckedOutByUser).Name)
					};
					throw ex;
				}
				flag2 = true;
			}
			sPReliabilityMonitor.Success();
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(19415903u, ULSCat.msoulscat_CMS_Publishing, ex2, "Page is either not checked out or it is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19415904u), $"Page is either not checked out or it is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(19415905u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while checking out SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19415906u), ex3);
			throw;
		}
		if (flag2)
		{
			SPList val2 = null;
			val2 = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
			SPListItem itemById = val2.GetItemById(base.Id);
			return new SitePage(itemById);
		}
		return null;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool Publish()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I4
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244634u) : TaggingUtilities.ReserveTag(18617121u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244635u) : TaggingUtilities.ReserveTag(18617122u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244636u) : TaggingUtilities.ReserveTag(18617123u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.Publish", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool result = false;
		try
		{
			SPListItem val = base.ListItem;
			if ((int)val.File.CheckOutType != 2 && ((SPMember)val.File.CheckedOutByUser).ID == ((SPMember)SPContext.Current.Web.CurrentUser).ID)
			{
				PromoteIfRequired(val);
				val.File.CheckIn(string.Empty, (SPCheckinType)1);
				result = true;
				sPReliabilityMonitor.Success();
			}
			else
			{
				if ((int)val.File.CheckOutType != 2 && ((SPMember)val.File.CheckedOutByUser).ID != ((SPMember)SPContext.Current.Web.CurrentUser).ID)
				{
					ClientServiceException ex = new ClientServiceException();
					ex.ErrorInformation = new ErrorInformation
					{
						HttpStatusCode = HttpStatusCode.Conflict,
						Message = string.Format(Resources.GetString("PageCheckedOutByAnotherUser"), ((SPPrincipal)val.File.CheckedOutByUser).Name)
					};
					throw ex;
				}
				if ((int)val.File.Level != 1 && base.ListItem.ParentList.EnableMinorVersions)
				{
					PromoteIfRequired(val);
					val.File.Publish(string.Empty);
					result = true;
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18617152u), $"Page is not checked out or it is checked out by someone else, or is already published or list is major version only. page-URL: {base.AbsoluteUrl}");
				}
			}
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(22365145u, ULSCat.msoulscat_CMS_Publishing, ex2, "Page is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22365146u), $"Page is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(18617153u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while publishing SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617154u), ex3);
			throw;
		}
		return result;
	}

	internal static void PromoteIfRequired(SPListItem item, bool useSystemUpdate = false)
	{
		try
		{
			bool flag = false;
			if (((SPItem)item)["PromotedState"] == null)
			{
				return;
			}
			switch ((PromotedState)Enum.Parse(typeof(PromotedState), ((SPItem)item)["PromotedState"].ToString()))
			{
			case PromotedState.PromoteOnPublish:
				SetFirstPublishedDate(item);
				((SPItem)item)["PromotedState"] = 2;
				flag = true;
				SendNewsPublishedNotification(item);
				break;
			case PromotedState.Promoted:
				flag = ShouldUpdateAndNotify(item);
				break;
			}
			if (flag)
			{
				if (useSystemUpdate)
				{
					item.SystemUpdate();
				}
				else
				{
					((SPItem)item).Update();
				}
			}
		}
		catch (ArgumentException)
		{
		}
	}

	private static void SetFirstPublishedDate(SPListItem item)
	{
		SPRegionalSettings val = null;
		val = ((item.Web.CurrentUser == null) ? SPContext.Current.RegionalSettings : (item.Web.CurrentUser.RegionalSettings ?? item.Web.RegionalSettings ?? SPContext.Current.RegionalSettings));
		SPTimeZone timeZone = val.TimeZone;
		((SPItem)item)["FirstPublishedDate"] = timeZone.UTCToLocalTime(DateTime.UtcNow);
	}

	private static void SendNewsPublishedNotification(SPListItem item)
	{
	}

	private static bool ShouldUpdateAndNotify(SPListItem item)
	{
		return false;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool PromoteToNews()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		if (FetchPromotedState(base.ListItem) != PromotedState.NotPromoted)
		{
			return true;
		}
		uint startTag = TaggingUtilities.ReserveTag(23341146u);
		uint successTag = TaggingUtilities.ReserveTag(23341147u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(23341148u);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.PromoteToNews", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool flag = false;
		try
		{
			SPListItem val = base.ListItem;
			if ((int)val.File.CheckOutType == 2 || ((SPMember)val.File.CheckedOutByUser).ID == ((SPMember)SPContext.Current.Web.CurrentUser).ID)
			{
				if (val.HasPublishedVersion)
				{
					((SPItem)val)["PromotedState"] = 1;
					PromoteIfRequired(val, useSystemUpdate: true);
				}
				else
				{
					((SPItem)val)["PromotedState"] = 2;
					((SPItem)val).Update();
				}
				return true;
			}
			ClientServiceException ex = new ClientServiceException();
			ex.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = HttpStatusCode.Conflict,
				Message = string.Format(Resources.GetString("PageCheckedOutByAnotherUser"), ((SPPrincipal)val.File.CheckedOutByUser).Name)
			};
			throw ex;
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(23341149u, ULSCat.msoulscat_CMS_Publishing, ex2, "Page is either not checked out or it is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23341150u), $"Page is either not checked out or it is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(23341151u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while promoting to news SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23341152u), ex3);
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool DemoteFromNews()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		if (promotedState != PromotedState.Promoted)
		{
			return true;
		}
		uint startTag = TaggingUtilities.ReserveTag(23341153u);
		uint successTag = TaggingUtilities.ReserveTag(23341154u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(23341155u);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.DemoteFromNews", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool flag = false;
		try
		{
			SPListItem val = base.ListItem;
			if ((int)val.File.CheckOutType == 2 || ((SPMember)val.File.CheckedOutByUser).ID == ((SPMember)SPContext.Current.Web.CurrentUser).ID)
			{
				((SPItem)val)["PromotedState"] = PromotedState.NotPromoted;
				((SPItem)val).Update();
				return true;
			}
			ClientServiceException ex = new ClientServiceException();
			ex.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = HttpStatusCode.Conflict,
				Message = string.Format(Resources.GetString("PageCheckedOutByAnotherUser"), ((SPPrincipal)val.File.CheckedOutByUser).Name)
			};
			throw ex;
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(23341184u, ULSCat.msoulscat_CMS_Publishing, ex2, "Page is either not checked out or it is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23341185u), $"Page is either not checked out or it is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(23341186u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while demoting from news SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23341187u), ex3);
			throw;
		}
	}

	[ClientCallableMethod(Name = "SaveDraft", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Default, IsBeta = true)]
	internal bool SaveDraft([ClientCallableParameter(Name = "sitePage", RESTfulParameterSource = RESTfulParameterSource.Body)] SitePageFieldsData sitePage)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244637u) : TaggingUtilities.ReserveTag(18617155u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244638u) : TaggingUtilities.ReserveTag(18617156u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244639u) : TaggingUtilities.ReserveTag(18617157u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.SaveDraft", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool result = false;
		try
		{
			if (sitePage == null)
			{
				throw new ArgumentNullException("sitePage");
			}
			base.Title = sitePage.Title;
			if (!string.IsNullOrEmpty(sitePage.CanvasJson1) && string.IsNullOrEmpty(sitePage.CanvasContent1))
			{
				CanvasJson1 = sitePage.CanvasJson1;
			}
			else
			{
				CanvasContent1 = sitePage.CanvasContent1;
			}
			if (!string.IsNullOrEmpty(sitePage.LayoutWebpartsContent))
			{
				LayoutWebpartsContent = sitePage.LayoutWebpartsContent;
			}
			SPListItem val = base.ListItem;
			if ((int)val.File.CheckOutType == 2 || ((SPMember)val.File.CheckedOutByUser).ID != ((SPMember)SPContext.Current.Web.CurrentUser).ID)
			{
				ClientServiceException ex = new ClientServiceException();
				ex.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.Conflict,
					Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
				};
				throw ex;
			}
			Update();
			if (base.ListItem.ParentList.EnableMinorVersions)
			{
				val.File.CheckIn(string.Empty, (SPCheckinType)0);
				result = true;
			}
			sPReliabilityMonitor.Success();
		}
		catch (ClientServiceException ex2)
		{
			ULS.SendExceptionTag(19785110u, ULSCat.msoulscat_CMS_Publishing, ex2, ex2.ErrorInformation.Message);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19785111u), ex2.ErrorInformation.Message);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(18617158u, ULSCat.msoulscat_CMS_Publishing, ex3, "Error while saving SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617159u), ex3);
			throw;
		}
		return result;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Update()
	{
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244640u) : TaggingUtilities.ReserveTag(18617160u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244641u) : TaggingUtilities.ReserveTag(18617161u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244642u) : TaggingUtilities.ReserveTag(18617162u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.Update", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			SPListItem val = base.ListItem;
			if (val != null && val.File != null && val.File.CheckedOutByUser != null && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				if (((SPMember)val.File.CheckedOutByUser).ID == ((SPMember)SPContext.Current.Web.CurrentUser).ID)
				{
					bool flag2 = false;
					if (!string.IsNullOrEmpty(newTitle))
					{
						if (string.IsNullOrEmpty(val.Title))
						{
							flag2 = true;
						}
						val[SPBuiltInFieldId.Title] = newTitle;
					}
					if (updateNeeded)
					{
						((SPItem)val).Update();
					}
					if (flag2)
					{
						RenamePage2(val);
					}
					sPReliabilityMonitor.Success();
					return;
				}
				ClientServiceException ex = new ClientServiceException();
				ex.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.Conflict,
					Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
				};
				throw ex;
			}
			Exception ex2 = new NullReferenceException();
			if (val == null)
			{
				ULS.SendExceptionTag(19214925u, ULSCat.msoulscat_CMS_Publishing, ex2, "item is null");
			}
			else if (val.File == null)
			{
				ULS.SendExceptionTag(19214926u, ULSCat.msoulscat_CMS_Publishing, ex2, "item.File is null");
			}
			else
			{
				if (val.File.CheckedOutByUser == null)
				{
					ClientServiceException ex3 = new ClientServiceException();
					ex3.ErrorInformation = new ErrorInformation
					{
						HttpStatusCode = HttpStatusCode.Conflict,
						Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
					};
					throw ex3;
				}
				if (SPContext.Current == null)
				{
					ULS.SendExceptionTag(19214928u, ULSCat.msoulscat_CMS_Publishing, ex2, "SPContext.Current is null");
				}
				else if (SPContext.Current.Web == null)
				{
					ULS.SendExceptionTag(19214929u, ULSCat.msoulscat_CMS_Publishing, ex2, "SPContext.Current.Web is null");
				}
				else if (SPContext.Current.Web.CurrentUser == null)
				{
					ULS.SendExceptionTag(19214930u, ULSCat.msoulscat_CMS_Publishing, ex2, "SPContext.Current.Web.CurrentUser is null");
				}
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19214931u), ex2);
			throw ex2;
		}
		catch (ClientServiceException ex4)
		{
			ULS.SendExceptionTag(19785112u, ULSCat.msoulscat_CMS_Publishing, ex4, "Page is either not checked out or it is checked out by someone else, URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19785113u), $"Page is either not checked out or it is checked out by someone else, URL: {base.AbsoluteUrl}");
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendExceptionTag(18617164u, ULSCat.msoulscat_CMS_Publishing, ex5, "Error while saving SitePage with URL: {0}", base.AbsoluteUrl);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617165u), ex5);
			throw;
		}
	}

	[ClientCallableMethod(Name = "SavePage", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void SavePage([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Default)] Stream pageStream)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20709854u) : TaggingUtilities.ReserveTag(20709855u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20709856u) : TaggingUtilities.ReserveTag(20709857u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20709858u) : TaggingUtilities.ReserveTag(20709859u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.SavePage", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		SPMonitoredScope val = new SPMonitoredScope("SitePage.SavePage", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
		try
		{
			SPListItem val2 = base.ListItem;
			if (val2 != null && val2.File != null && val2.File.CheckedOutByUser != null && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				if (((SPMember)val2.File.CheckedOutByUser).ID == ((SPMember)SPContext.Current.Web.CurrentUser).ID)
				{
					UpdateListItemFromStream(pageStream);
					sPReliabilityMonitor.Success();
					return;
				}
				ClientServiceException ex = new ClientServiceException();
				ex.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.Conflict,
					Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
				};
				throw ex;
			}
			Exception ex2 = new NullReferenceException();
			if (val2 == null)
			{
				ULS.SendExceptionTag(20709888u, ULSCat.msoulscat_CMS_Publishing, ex2, "item is null");
			}
			else if (val2.File == null)
			{
				ULS.SendExceptionTag(20709889u, ULSCat.msoulscat_CMS_Publishing, ex2, "item.File is null");
			}
			else
			{
				if (val2.File.CheckedOutByUser == null)
				{
					ClientServiceException ex3 = new ClientServiceException();
					ex3.ErrorInformation = new ErrorInformation
					{
						HttpStatusCode = HttpStatusCode.Conflict,
						Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
					};
					throw ex3;
				}
				if (SPContext.Current == null)
				{
					ULS.SendExceptionTag(20709891u, ULSCat.msoulscat_CMS_Publishing, ex2, "SPContext.Current is null");
				}
				else if (SPContext.Current.Web == null)
				{
					ULS.SendExceptionTag(20709892u, ULSCat.msoulscat_CMS_Publishing, ex2, "SPContext.Current.Web is null");
				}
				else if (SPContext.Current.Web.CurrentUser == null)
				{
					ULS.SendExceptionTag(20709893u, ULSCat.msoulscat_CMS_Publishing, ex2, "SPContext.Current.Web.CurrentUser is null");
				}
			}
			throw ex2;
		}
		catch (ClientServiceException ex4)
		{
			HandleClientServiceExceptionForSave(ex4, sPReliabilityMonitor, TaggingUtilities.ReserveTag(22594657u), TaggingUtilities.ReserveTag(22594658u), TaggingUtilities.ReserveTag(22594659u));
			throw;
		}
		catch (Exception ex5)
		{
			handleSaveFailures(sPReliabilityMonitor, ex5, TaggingUtilities.ReserveTag(22389155u), TaggingUtilities.ReserveTag(20709898u), 20709897u);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "SavePageAsDraft", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Default, IsBeta = true)]
	internal bool SavePageAsDraft([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Default)] Stream pageStream)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20709899u) : TaggingUtilities.ReserveTag(20709900u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20709901u) : TaggingUtilities.ReserveTag(20709902u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20709903u) : TaggingUtilities.ReserveTag(20709904u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.SavePageAsDraft", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		SPMonitoredScope val = new SPMonitoredScope("SitePage.SavePageAsDraft", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
		try
		{
			bool result = false;
			try
			{
				SPListItem val2 = base.ListItem;
				if (val2 == null)
				{
					Exception ex = new NullReferenceException();
					ULS.SendExceptionTag(20709905u, ULSCat.msoulscat_CMS_Publishing, ex, "list item for page is null");
					throw ex;
				}
				if ((int)val2.File.CheckOutType == 2 || ((SPMember)val2.File.CheckedOutByUser).ID != ((SPMember)SPContext.Current.Web.CurrentUser).ID)
				{
					ClientServiceException ex2 = new ClientServiceException();
					ex2.ErrorInformation = new ErrorInformation
					{
						HttpStatusCode = HttpStatusCode.Conflict,
						Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
					};
					throw ex2;
				}
				UpdateListItemFromStream(pageStream);
				if (base.ListItem.ParentList.EnableMinorVersions)
				{
					val2.File.CheckIn(string.Empty, (SPCheckinType)0);
					result = true;
				}
				sPReliabilityMonitor.Success();
			}
			catch (ClientServiceException ex3)
			{
				HandleClientServiceExceptionForSave(ex3, sPReliabilityMonitor, TaggingUtilities.ReserveTag(22594688u), TaggingUtilities.ReserveTag(22594689u), TaggingUtilities.ReserveTag(22594690u));
				throw;
			}
			catch (Exception ex4)
			{
				handleSaveFailures(sPReliabilityMonitor, ex4, TaggingUtilities.ReserveTag(22389185u), TaggingUtilities.ReserveTag(20709909u), 20709908u);
				throw;
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "Copy", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SitePage Copy()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.Copy", TaggingUtilities.ReserveTag(0u), TaggingUtilities.ReserveTag(0u), TaggingUtilities.ReserveTag(0u), (SPLogType)0);
		try
		{
			int num = 1;
			SPMonitoredScope val = new SPMonitoredScope("SitePageCollection.Copy", 2000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num) });
			try
			{
				SitePage sitePage = new SitePage(base.ListItem);
				PromotedState promotedState = sitePage.PromotedState;
				if (promotedState == PromotedState.Promoted)
				{
					promotedState = PromotedState.PromoteOnPublish;
				}
				SitePageCreationInfo sitePageCreationInfo = new SitePageCreationInfo();
				sitePageCreationInfo.CanvasContent1 = sitePage.CanvasContent1;
				sitePageCreationInfo.ContentTypeId = ((object)base.ListItem.ContentTypeId/*cast due to .constrained prefix*/).ToString();
				sitePageCreationInfo.SourceItemId = ((SPItem)base.ListItem).ID;
				sitePageCreationInfo.LayoutWebpartsContent = sitePage.LayoutWebpartsContent;
				sitePageCreationInfo.PageLayoutType = sitePage.PageLayoutType;
				sitePageCreationInfo.PromotedState = promotedState;
				SitePageCreationInfo sitePageInfo = sitePageCreationInfo;
				SitePageCollection sitePageCollection = new SitePageCollection(base.ListItem);
				sPReliabilityMonitor.Success();
				return sitePageCollection.Create(sitePageInfo);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SitePageCollection.CopyFields failed. Exception : {0}", ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal static void CopyFields(SPListItem source, SPListItem destination)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.CopyFields", TaggingUtilities.ReserveTag(0u), TaggingUtilities.ReserveTag(0u), TaggingUtilities.ReserveTag(0u), (SPLogType)0);
		try
		{
			IEnumerable<SPField> fieldsForClientForms = source.ParentList.GetFieldsForClientForms(source.ContentType, (SPControlMode)2);
			foreach (SPField item in fieldsForClientForms)
			{
				if (!excludedFields.Contains(item.InternalName))
				{
					destination[item.Id] = source[item.Id];
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(0u, ULSCat.msoulscat_CMS_Publishing, ex, "SitePageCollection.CopyFields failed");
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableMethod(Name = "SharePagePreviewByEmail", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void SharePagePreviewByEmail([ClientCallableParameter(Name = "sharePagePreviewByEmailData", RESTfulParameterSource = RESTfulParameterSource.Path)] SharePagePreviewByEmailFieldsData sharePagePreviewByEmailData)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSPPagesSharePageByEmail))
		{
			ULS.SendTraceTag(21767301u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Flight:WexSPPagesSharePageByEmail was closed");
			throw new SPExperimentalFeatureException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.SharePageByEmail", TaggingUtilities.ReserveTag(21767302u), TaggingUtilities.ReserveTag(21767303u), TaggingUtilities.ReserveTag(21767304u), (SPLogType)0);
		if (base.ListItem == null)
		{
			string message = Resources.GetString("ListItemNullError");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21767305u), message);
			throw new NullReferenceException(message);
		}
		try
		{
			if (sharePagePreviewByEmailData == null || sharePagePreviewByEmailData.RecipientEmails == null || sharePagePreviewByEmailData.RecipientEmails.Length == 0)
			{
				string message2 = Resources.GetString("SharePageByEmailParamsError");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21767306u), message2);
				throw new ArgumentException(message2);
			}
			List<string> emailAddresses = new List<string>(sharePagePreviewByEmailData.RecipientEmails);
			SharePageNotificationHelper.SendPagePreviewToNotification(base.ListItem.Web, base.ListItem, sharePagePreviewByEmailData.Message, emailAddresses);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			if (ex is WebException)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21767307u), $"SharePageByEmail Unexpected failure. WebException: {ex.Message}");
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21767308u), $"SharePageByEmail Unexpected failure. Exception: {ex.Message}");
			}
			throw;
		}
	}

	private void handleSaveFailures(SPReliabilityMonitor monitor, Exception ex, uint expectedFailureTag, uint unexpectedFailureTag, uint ulsTag)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendExceptionTag(ulsTag, ULSCat.msoulscat_CMS_Publishing, ex, "Error while saving SitePage with URL: {0}", base.AbsoluteUrl);
		if (ex is SPException && ((SPException)ex).ErrorCode == -2130575282)
		{
			monitor.ExpectedFailure(expectedFailureTag, ex);
		}
		else
		{
			monitor.UnexpectedFailure(unexpectedFailureTag, ex);
		}
	}

	private void UpdateListItemFromStream(Stream pageStream)
	{
		//IL_0167: Expected O, but got Unknown
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20709910u) : TaggingUtilities.ReserveTag(20709911u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20709912u) : TaggingUtilities.ReserveTag(20709913u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20709914u) : TaggingUtilities.ReserveTag(20709915u));
		SPListItem val = base.ListItem;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.UpdateListItemFromStream", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			SitePageFieldsData sitePageFieldsData = null;
			using (Stream stream = pageStream)
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SitePageFieldsData));
				sitePageFieldsData = dataContractJsonSerializer.ReadObject(stream) as SitePageFieldsData;
			}
			if (sitePageFieldsData != null)
			{
				if (val != null)
				{
					bool flag2 = false;
					if (!string.IsNullOrEmpty(sitePageFieldsData.Title))
					{
						if (string.IsNullOrEmpty(val.Title))
						{
							flag2 = true;
						}
						val[SPBuiltInFieldId.Title] = sitePageFieldsData.Title;
					}
					if (!string.IsNullOrEmpty(sitePageFieldsData.CanvasJson1) && string.IsNullOrEmpty(sitePageFieldsData.CanvasContent1))
					{
						CanvasJson1 = sitePageFieldsData.CanvasJson1;
					}
					else
					{
						CanvasContent1 = sitePageFieldsData.CanvasContent1;
					}
					if (!string.IsNullOrEmpty(sitePageFieldsData.LayoutWebpartsContent))
					{
						LayoutWebpartsContent = sitePageFieldsData.LayoutWebpartsContent;
					}
					base.BannerImageUrl = sitePageFieldsData.BannerImageUrl;
					try
					{
						if (updateNeeded)
						{
							((SPItem)val).Update();
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						if (ex2.ErrorCode == -2130575328)
						{
							base.BannerImageUrl = string.Empty;
							((SPItem)val).Update();
							ClientServiceException ex3 = new ClientServiceException();
							ex3.ErrorInformation = new ErrorInformation
							{
								HttpStatusCode = HttpStatusCode.RequestEntityTooLarge,
								Message = Resources.GetString("PageIsNotCheckoutOutToCurrentUser")
							};
							throw ex3;
						}
						throw;
					}
					if (flag2)
					{
						RenamePage2(val);
					}
					sPReliabilityMonitor.Success();
					return;
				}
				Exception ex4 = new NullReferenceException();
				ULS.SendExceptionTag(20709916u, ULSCat.msoulscat_CMS_Publishing, ex4, "list item for page is null");
				throw ex4;
			}
			Exception ex5 = new NullReferenceException();
			ULS.SendExceptionTag(20709917u, ULSCat.msoulscat_CMS_Publishing, ex5, "Parsing Error while constructing the SitePageFieldData Object");
			throw ex5;
		}
		catch (Exception ex6)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20709918u), ex6);
			ULS.SendTraceTag(20709919u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Error while updating list item with id {0}. Error: {1}", ((SPItem)val).ID, ex6);
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void RenamePage2(SPListItem item)
	{
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20267102u) : TaggingUtilities.ReserveTag(20267103u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20267104u) : TaggingUtilities.ReserveTag(20267105u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20267106u) : TaggingUtilities.ReserveTag(20267107u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.Rename2", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			SPFolder parentFolder = item.File.ParentFolder;
			string uniqueFileName = SitePageUtility.GetUniqueFileName(parentFolder, item.Title);
			string text = CommonUtilities.ConcatUrls(parentFolder.Url, uniqueFileName);
			item.File.MoveTo(SPResourcePath.FromDecodedUrl(text), (SPMoveOperations)0);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20267136u), ex);
			ULS.SendTraceTag(20267137u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Error while renaming the page with id {0}. Error: {1}", ((SPItem)item).ID, ex);
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	private void RenamePage(SPListItem item)
	{
		PromotedState promotedState = FetchPromotedState(base.ListItem);
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244643u) : TaggingUtilities.ReserveTag(19708053u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244672u) : TaggingUtilities.ReserveTag(19708054u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244673u) : TaggingUtilities.ReserveTag(19708055u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.Rename", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			string arg = SitePageUtility.ComputeFileName(item.Title);
			string url = item.ParentList.RootFolder.Url;
			string text = CommonUtilities.ConcatUrls(url, $"{arg}.aspx");
			bool flag2 = false;
			int num = 2;
			while (!flag2 && num <= 10)
			{
				SPFile val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(guidUseSPResourcePath, "1/31/2017", "SitePage.RenamePageSwitchId")) ? SPContext.Current.Web.GetFile(text) : SPContext.Current.Web.GetFile(SPResourcePath.FromDecodedUrl(text)));
				if (val.Exists)
				{
					text = CommonUtilities.ConcatUrls(url, $"{arg} ({checked(num++)}).aspx");
				}
				else
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				item.File.MoveTo(text);
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(18617163u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Successfully renamed the page with id {0}", ((SPItem)item).ID);
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19708056u), $"Couldn't find a unique name to rename for page {newTitle}");
				ULS.SendTraceTag(19708057u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Couldn't find a unique name to rename for page with id {0}", ((SPItem)item).ID);
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19708058u), ex);
			ULS.SendTraceTag(19708059u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Error while renaming the page with id {0}. Error: {1}", ((SPItem)item).ID, ex);
			throw;
		}
	}

	private static string ExtractDescription(string html)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		checked
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.ExtractDescription", TaggingUtilities.ReserveTag(19768399u), TaggingUtilities.ReserveTag(19768400u), TaggingUtilities.ReserveTag(19768401u), (SPLogType)0))
			{
				SPMonitoredScope val = new SPMonitoredScope("SitePage.ExtractDescription.Counter", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
				try
				{
					if (!string.IsNullOrEmpty(html))
					{
						try
						{
							StringBuilder stringBuilder = new StringBuilder(250);
							HtmlParser val2 = new HtmlParser();
							IHtmlDocument val3 = val2.Parse(html);
							ITreeWalker val4 = ((IDocument)val3).CreateTreeWalker((INode)(object)((IDocument)val3).Body, (FilterSettings)4, (NodeFilter)((INode n) => (!n.ParentElement.HasAttribute("data-sp-componentId") && !n.ParentElement.HasAttribute("data-sp-prop-name")) ? ((FilterResult)1) : ((FilterResult)3)));
							while (true)
							{
								INode obj = val4.ToNext();
								IText val5;
								if ((val5 = (IText)(object)((obj is IText) ? obj : null)) == null)
								{
									break;
								}
								string text = val5.Text.Trim();
								if (text.Length == 0)
								{
									continue;
								}
								int num = Math.Min(250 - stringBuilder.Length, text.Length);
								stringBuilder.Append(text.Substring(0, num));
								if (stringBuilder.Length == 250)
								{
									if (num != text.Length)
									{
										if (num < text.Length)
										{
											stringBuilder[249] = '…';
										}
										break;
									}
								}
								else if (stringBuilder.Length < 250)
								{
									stringBuilder.Append(' ');
								}
							}
							if (stringBuilder.Length > 0 && char.IsWhiteSpace(stringBuilder[stringBuilder.Length - 1]))
							{
								stringBuilder.Length--;
							}
							sPReliabilityMonitor.Success();
							return stringBuilder.ToString();
						}
						catch (Exception ex)
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19768402u), ex);
							ULS.SendTraceTag(19768403u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Can't extract description: {0}", ex.ToString());
							return string.Empty;
						}
					}
					sPReliabilityMonitor.Success();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return string.Empty;
		}
	}

	internal static PromotedState FetchPromotedState(SPListItem item)
	{
		PromotedState result = PromotedState.NotPromoted;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePage.TryGetPromotedState", TaggingUtilities.ReserveTag(24446429u), TaggingUtilities.ReserveTag(24446430u), TaggingUtilities.ReserveTag(24446431u), (SPLogType)0))
		{
			try
			{
				if (((SPItem)item)["PromotedState"] != null)
				{
					if (Enum.TryParse<PromotedState>(((SPItem)item)["PromotedState"].ToString(), out result))
					{
						sPReliabilityMonitor.Success();
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24446432u), "Unable to parse PromotedStateFieldName");
					}
				}
			}
			catch (ArgumentException ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24446433u), ex);
			}
		}
		return result;
	}

	private static void SendNotification(SPListItem item, string notificationType)
	{
	}

	private void HandleClientServiceExceptionForSave(ClientServiceException ex, SPReliabilityMonitor monitor, uint conflictTag, uint bannerImageTag, uint unexpectedErrorTag)
	{
		if (ex.ErrorInformation.HttpStatusCode == HttpStatusCode.Conflict)
		{
			ULS.SendExceptionTag(conflictTag, ULSCat.msoulscat_CMS_Publishing, ex, ex.ErrorInformation.Message);
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(conflictTag), ex.ErrorInformation.Message);
		}
		else if (ex.ErrorInformation.HttpStatusCode == HttpStatusCode.RequestEntityTooLarge)
		{
			ULS.SendExceptionTag(bannerImageTag, ULSCat.msoulscat_CMS_Publishing, ex, "Page Has Invalid Banner URL, Page URL: {0}", base.AbsoluteUrl);
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(bannerImageTag), $"Page Has Invalid Banner URL, Page URL: {base.AbsoluteUrl}");
		}
		else
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(unexpectedErrorTag), "Unknown Error");
		}
	}
}

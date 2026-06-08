using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class TemplatePickerUtil
{
	private TemplatePickerUtil()
	{
	}

	public static void ApplyWebTemplateAndRedirect(SPSiteAdministration siteAdministration, string strWebTemplate, string strRedirect, bool bCreateDefaultGroups, Page page, bool bDeleteOnError)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		SPRedirectFlags val = (SPRedirectFlags)1;
		SPLongOperation val2 = new SPLongOperation(page);
		if (flag)
		{
			val2.Begin();
		}
		try
		{
			if (!string.IsNullOrEmpty(strWebTemplate) && strWebTemplate.Length <= 127)
			{
				siteAdministration.ApplyWebTemplate(strWebTemplate);
			}
		}
		catch (Exception ex)
		{
			if (bDeleteOnError)
			{
				string url = siteAdministration.Url;
				ULS.SendTraceTag(1664694114u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Exception attempting to ApplyWebTemplate to SPSite {0}:\n{1}\nAttempting to delete the site collection.", new object[2]
				{
					url,
					ex.ToString()
				});
				try
				{
					siteAdministration.Delete();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1664694115u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Exception attempting to delete SPSite {0} after ApplyWebTemplate failure:\n{1}\n", new object[2]
					{
						url,
						ex2.ToString()
					});
				}
			}
			throw;
		}
		bool flag2 = siteAdministration.RootWeb.Request.UseDefaultAssociatedGroups(siteAdministration.RootWeb.Url);
		if (bCreateDefaultGroups && flag2)
		{
			siteAdministration.RootWeb.Invalidate();
			SPUtilityInternal.CreateDefaultSharePointGroups(siteAdministration.RootWeb, siteAdministration.OwnerLoginName, siteAdministration.SecondaryContactLoginName);
		}
		val2.End(strRedirect, val, HttpContext.Current, (string)null);
	}

	public static void ApplyWebTemplateAndRedirect(SPWeb Web, string strWebTemplate, bool? bSharedNav, bool bOnTopNav, bool bOnQuickLaunch, Page page, bool bDeleteOnError)
	{
		ApplyWebTemplateAndRedirect(Web, strWebTemplate, bSharedNav, bOnTopNav, bOnQuickLaunch, page, bDeleteOnError, (SPFeatureDependencyErrorBehavior)1, out var _);
	}

	internal static void ApplyWebTemplateAndRedirect(SPWeb Web, string strWebTemplate, bool? bSharedNav, bool bOnTopNav, bool bOnQuickLaunch, Page page, bool bDeleteOnError, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_01f2: Expected O, but got Unknown
		//IL_0281: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if ((int)featureDependencyErrorBehavior != 2)
		{
			SPLongOperation val = new SPLongOperation(page);
			if (flag)
			{
				val.Begin();
			}
		}
		string text = Web.Url;
		bool flag2 = false;
		SPRedirectFlags val2 = (SPRedirectFlags)1;
		featureDependencyErrors = null;
		ULS.SendTraceTag(3549316u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "TemplatePickerUtil.ApplyWebTemplateAndRedirect: start");
		try
		{
			if (!string.IsNullOrEmpty(strWebTemplate) && strWebTemplate.Length <= 127)
			{
				Web.ApplyWebTemplate(strWebTemplate, page, featureDependencyErrorBehavior, ref featureDependencyErrors);
			}
		}
		catch (Exception ex)
		{
			string text2 = text;
			ULS.SendTraceTag(3549317u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Exception attempting to ApplyWebTemplate to SPWeb {0}:\n{1}\n", new object[2]
			{
				text2,
				ex.ToString()
			});
			if (bDeleteOnError)
			{
				ULS.SendTraceTag(1664694116u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Attempting to delete the site collection because ApplyWebTemplate on SPWeb {0} failed", new object[1] { text2 });
				try
				{
					Web.Delete();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1664694117u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Exception attempting to delete SPWeb {0} after ApplyWebTemplate failure:\n{1}\n", new object[2]
					{
						text2,
						ex2.ToString()
					});
				}
			}
			throw;
		}
		if ((int)featureDependencyErrorBehavior != 3 && featureDependencyErrors != null && bDeleteOnError)
		{
			try
			{
				Web.Delete();
				return;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(3008536u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Exception attempting to delete SPWeb {0} after ApplyWebTemplate returned feature dependency warnings.\n{1}\n", new object[2]
				{
					text,
					ex3.ToString()
				});
				return;
			}
		}
		GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			if (bSharedNav.HasValue)
			{
				Web.Navigation.UseShared = bSharedNav.Value;
			}
			if (bOnTopNav)
			{
				ULS.SendTraceTag(3549318u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "TemplatePickerUtil.ApplyWebTemplateAndRedirect.bOnTopNav: start");
				SPNavigationNodeCollection val4 = null;
				if (!Web.ParentWeb.Navigation.UseShared)
				{
					val4 = Web.ParentWeb.Navigation.TopNavigationBar;
				}
				if (val4 != null)
				{
					SPNavigationNode val5 = Web.Navigation.CreateHomeNode(Web.Title);
					try
					{
						val4.AddAsLast(val5);
						ULS.SendTraceTag(3549319u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "TemplatePickerUtil.ApplyWebTemplateAndRedirect.bOnTopNav: success");
					}
					catch (SPException ex4)
					{
						SPException ex5 = ex4;
						ULS.SendTraceTag(3549320u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "The page was created in Draft mode, but the attempt to add this page to the top navigation failed, because the publishing feature left the page in Draft mode. Failed with exception {0}", new object[1] { ((object)ex5).ToString() });
					}
				}
			}
			if (bOnQuickLaunch)
			{
				ULS.SendTraceTag(3549321u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "TemplatePickerUtil.ApplyWebTemplateAndRedirect.bOnQuickLaunch: start");
				SPNavigationNode val6 = Web.Navigation.CreateHomeNode(Web.Title);
				try
				{
					Web.ParentWeb.Navigation.AddToQuickLaunchInternal(val6, 1026);
					ULS.SendTraceTag(3549322u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "TemplatePickerUtil.ApplyWebTemplateAndRedirect.bOnQuickLaunch: success");
				}
				catch (SPException ex6)
				{
					SPException ex7 = ex6;
					ULS.SendTraceTag(3549323u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "The page was created in Draft mode, but the attempt to add this page to the quick launch failed, because the publishing feature left the page in Draft mode. Failed with exception {0}", new object[1] { ((object)ex7).ToString() });
				}
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		string executeUrl = Web.ExecuteUrl;
		if (!string.IsNullOrEmpty(executeUrl))
		{
			text = text + "/" + executeUrl;
			flag2 = true;
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(Web))
		{
			string value = SPRequestParameterUtility.GetValue<string>(page.Request, "Web");
			if (value != null)
			{
				SPWeb val7 = Web.Site.OpenWeb(value);
				string value2 = SPRequestParameterUtility.GetValue<string>(page.Request, "List");
				int value3 = SPRequestParameterUtility.GetValue<int?>(page.Request, "Item").Value;
				string value4 = SPRequestParameterUtility.GetValue<string>(page.Request, "FieldSource");
				string value5 = SPRequestParameterUtility.GetValue<string>(page.Request, "CPLinkSource");
				text = SPMeeting.GetMeetingInformation(Web).LinkWithEvent(val7, value2, value3, value4, value5);
				flag2 = true;
				val7.Close();
			}
		}
		if (Web.Request.UseDefaultAssociatedGroups(Web.Url) && (Web.IsRootWeb || ((SPSecurableObject)Web).HasUniqueRoleAssignments))
		{
			string text3 = SPUtility.GetWebLayoutsFolder(Web) + "permsetup.aspx?HideCancel=1&NextUsing=";
			if (flag2)
			{
				text3 += SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(text, false));
			}
			else
			{
				string value6 = SPRequestParameterUtility.GetValue<string>(page.Request, "Source");
				if (!string.IsNullOrEmpty(value6) && SPUtility.RedirectValidate(HttpUtility.UrlDecode(value6), HttpContext.Current))
				{
					string text4 = HttpUtility.UrlDecode(value6);
					text3 += SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(text4, false));
				}
				else
				{
					text3 += SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(text, false));
				}
				flag2 = true;
			}
			text = text3;
		}
		if (!flag2)
		{
			val2 = (SPRedirectFlags)(val2 | 0x10);
		}
		ULS.SendTraceTag(3549324u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "TemplatePickerUtil.ApplyWebTemplateAndRedirect: success");
		SPLongOperation currentLongOperation = SPLongOperation.CurrentLongOperation;
		if (currentLongOperation != null)
		{
			currentLongOperation.End(text, val2, HttpContext.Current, (string)null);
		}
		else
		{
			ULS.SendTraceTag(3008537u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)50, "There should have been an active long operation, but none was found.");
		}
	}

	internal static void ShowFeatureDependencyErrors(Page page, HtmlInputHidden featureDependencyErrorBehaviorHiddenInput, Button retryButton, ICollection<SPFeatureDependencyError> featureDependencyErrors)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		Verify.ArgumentNotNullTag(3008538u, ULSCat.msoulscat_WSS_Topology, (object)featureDependencyErrors, "featureDependencyErrors");
		List<SPFeatureDependencyError> list = new List<SPFeatureDependencyError>();
		foreach (SPFeatureDependencyError featureDependencyError in featureDependencyErrors)
		{
			if ((int)featureDependencyError.ErrorType >= 100)
			{
				list.Add(featureDependencyError);
			}
		}
		string text;
		string text2;
		string text3;
		if (list.Count > 0)
		{
			text = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_Critical_Paragraph1", new object[0]));
			text2 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_Critical_Paragraph2", new object[0]));
			text3 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_OKButton", new object[0]));
		}
		else
		{
			text = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_Ignorable_Paragraph1", new object[0]));
			text2 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_Ignorable_Paragraph2", new object[0]));
			text3 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_CancelButton", new object[0]));
		}
		string text4 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_DescriptionHeader", new object[0]));
		string text5 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_ScopeHeader", new object[0]));
		string text6 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_IdHeader", new object[0]));
		string text7 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_ErrorHeader", new object[0]));
		string text8 = SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_WarningDialog_IgnoreButton", new object[0]));
		string value = "<div style=\"width: 55em;\"> <p>" + text + "</p> <div class=\"ms-table\"> <div class=\"ms-tableRow ms-bold ms-verticalAlignTop ms-alignLeft \"> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> " + text4 + "</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> " + text5 + "</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> " + text6 + "</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> " + text7 + "</div> </div> ";
		string value2 = "</div> <br /> <p>" + text2 + "</p> <br /> <p align=\"right\"> " + ((list.Count > 0) ? string.Empty : ("<input type=\"button\" id=\"__FeatureDependencyErrors_IgnoreButton\" value=\"" + text8 + "\" onclick=\"__FeatureDependencyErrors_DoIgnore();\" /> ")) + "<input type=\"button\" id=\"__FeatureDependencyErrors_CancelButton\" value=\"" + text3 + "\" onclick=\"__FeatureDependencyErrors_DoCancel();\" /> </p> </div> ";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		IEnumerable<SPFeatureDependencyError> enumerable = ((list.Count > 0) ? list : featureDependencyErrors);
		foreach (SPFeatureDependencyError item in enumerable)
		{
			stringBuilder.Append(item.ToTableRow());
		}
		stringBuilder.Append(value2);
		string text9 = SPResource.GetString("WebTemplate_WarningDialog_Title", new object[0]);
		string text10 = "\r\n                                    ExecuteOrDelayUntilBodyLoaded(function() {\r\n                                        EnsureScript(\r\n                                            'sp.ui.dialog.js', \r\n                                            TypeofFullName('SP.UI.ModalDialog.showModalDialog'), \r\n                                            function() {\r\n                                                __FeatureDependencyErrors_DoIgnore = function() { \r\n                                                            SP.UI.ModalDialog.commonModalDialogClose(0, 1);\r\n                                                            document.getElementsByName('" + featureDependencyErrorBehaviorHiddenInput.UniqueID + "')[0].value = '" + ((object)(SPFeatureDependencyErrorBehavior)3).ToString() + "'; \r\n                                                            document.getElementsByName('" + retryButton.UniqueID + "')[0].click(); \r\n                                                        };\r\n                                                __FeatureDependencyErrors_DoCancel = function() { \r\n                                                            SP.UI.ModalDialog.commonModalDialogClose(0, 0);\r\n                                                        };\r\n                                                var wrapperElement = document.createElement('div'); \r\n                                                wrapperElement.innerHTML = '" + stringBuilder.ToString() + "'; \r\n                                                var dialogOptions = { title: '" + text9 + "', html: wrapperElement };\r\n                                                SP.UI.ModalDialog.showModalDialog(dialogOptions);\r\n                                            });\r\n                                    });\r\n                    \r\n                                    ";
		SPPageContentManager.RegisterStartupScript(page, page.GetType(), "__FeatureDependencyErrors__", text10);
	}

	internal static SPFeatureDependencyErrorBehavior GetFeatureDependencyErrorBehavior(LayoutsPageBase page, HtmlInputHidden featureDependencyErrorBehaviorHiddenInput)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (((UnsecuredLayoutsPageBase)page).Web.Site.CompatibilityLevel < 15)
		{
			return (SPFeatureDependencyErrorBehavior)1;
		}
		string value = featureDependencyErrorBehaviorHiddenInput.Value;
		if (string.IsNullOrEmpty(value))
		{
			return (SPFeatureDependencyErrorBehavior)2;
		}
		return (SPFeatureDependencyErrorBehavior)Enum.Parse(typeof(SPFeatureDependencyErrorBehavior), value);
	}
}

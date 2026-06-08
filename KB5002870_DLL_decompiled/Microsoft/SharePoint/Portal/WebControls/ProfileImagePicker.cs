using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileImagePicker : WebControl
{
	private const string tempPrefix = "temp_ABB55201";

	private const string tempAttachmentPrefix = "img_BRT1023_";

	private const string tempFileAttachmentPrefix = "doc_TYO3591_";

	private string m_strErrorMsg = string.Empty;

	private ProfileType m_profileType = ProfileType.User;

	private bool m_isFeedAttachment;

	private bool m_isFileAttachment;

	private int m_nMaxBytes = 5000000;

	private int m_nTextboxSize = 30;

	private string strFilePath;

	private bool IsError
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				return ErrorControl.ErrorText.Length != 0;
			}
			return m_strErrorMsg.Length != 0;
		}
	}

	private bool IsSuccessfulSave
	{
		get
		{
			if (Page.IsPostBack)
			{
				return !IsError;
			}
			return false;
		}
	}

	public int MaxBytes
	{
		get
		{
			return m_nMaxBytes;
		}
		set
		{
			m_nMaxBytes = value;
		}
	}

	public int TextboxSize
	{
		get
		{
			return m_nTextboxSize;
		}
		set
		{
			m_nTextboxSize = value;
		}
	}

	public PageLevelError ErrorControl { get; set; }

	public void clickOK(object sender, EventArgs e)
	{
		btnOk_Click(sender, e);
	}

	protected override void OnInit(EventArgs ea)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			((DialogMaster)Page.Master).OkButton.Click += btnOk_Click;
			((DialogMaster)Page.Master).OkButton.Attributes.Add("AccessKey", StringResourceManager.GetString((LocStringId)852));
		}
		base.OnInit(ea);
	}

	protected override void OnLoad(EventArgs ea)
	{
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Type");
		if (value != null && value.Equals("Organization", StringComparison.InvariantCultureIgnoreCase))
		{
			m_profileType = ProfileType.Organization;
		}
		m_isFeedAttachment = string.Equals(SPRequestParameterUtility.GetValue<string>(Page.Request, "FeedAttachment"), true.ToString(), StringComparison.OrdinalIgnoreCase);
		if (m_isFeedAttachment)
		{
			m_isFileAttachment = string.Equals(SPRequestParameterUtility.GetValue<string>(Page.Request, "FileAttachment"), true.ToString(), StringComparison.OrdinalIgnoreCase);
		}
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		if (!IsError)
		{
			SaveFileToPersonalSite();
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.WriteLine("<table class='ms-main' cellspacing=0 cellpadding=0 height='100%' width='100%' valign=top bgcolor='#EEEEEE'>");
			output.Write("<tr>");
			output.WriteLine("<td width='15px' rowspan=2>&nbsp;</td>");
			output.WriteLine("<td class='ms-descriptiontext'>");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1904), (TextWriter)output);
			output.WriteLine("</td>");
			output.WriteLine("<td width='15px'>&nbsp;</td>");
			output.WriteLine("</tr>");
			output.WriteLine("<tr><td><br>");
			if (IsError)
			{
				output.WriteLine("<div class='ms-error'>");
				SPHttpUtility.HtmlEncode(m_strErrorMsg, (TextWriter)output);
				output.WriteLine("</div>");
			}
		}
		else
		{
			output.WriteLine("<table class='ms-main' cellspacing=0 cellpadding=0 height='100%' width='100%' valign=top >");
			output.WriteLine("<tr><td>");
		}
		if (IsSuccessfulSave)
		{
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode((strFilePath != null) ? strFilePath : "");
			string value = "\r\n                if (window.parent.frameElement && window.parent.frameElement.commitPopup)\r\n                {\r\n                    window.parent.frameElement.commitPopup('" + text + "');\r\n                }\r\n                else if (window.frameElement && window.frameElement.commitPopup)\r\n                {\r\n                    window.frameElement.commitPopup('" + text + "');\r\n                }\r\n                else\r\n                {\r\n                    window.parent.close();\r\n                }";
			output.Write("<script type=\"text/javascript\">");
			output.Write(value);
			output.Write("</script>");
		}
		else
		{
			output.Write("<input dir=ltr type=file ");
			if (!m_isFileAttachment)
			{
				output.Write("accept=\"image/*\" ");
			}
			output.Write("size='");
			HttpEncodingUtility.HtmlAttributeEncode(TextboxSize.ToString(CultureInfo.InvariantCulture), output);
			output.WriteLine("'id='profileimagepickerinput' name='picture'>");
			string value2 = "\r\n                    (function() {\r\n                        var disableElement = function(element) {\r\n                            element.disabled = true;\r\n                            element.style.cursor = 'wait';\r\n                        };\r\n                        var disableElementById = function(id) {\r\n                            var element = document.getElementById(id);\r\n                            if (element) {\r\n                                disableElement(element);\r\n                            }\r\n                        }\r\n                        var form = document.getElementById('aspnetForm');\r\n                        var realSubmit = form.submit;\r\n                        form.submit = function() {\r\n                            if (realSubmit) {\r\n                                realSubmit.apply(form, arguments);\r\n                            }\r\n                            form.style.cursor = 'wait';\r\n                            disableElementById('profileimagepickerinput');\r\n                            disableElementById('ctl00_PlaceHolderMain_ctl02_RptControls_OkButton');\r\n                        };\r\n                    })();\r\n                ";
			output.Write("<script type=\"text/javascript\">");
			output.Write(value2);
			output.Write("</script>");
		}
		output.WriteLine("</td></tr>");
		output.WriteLine("<tr height='100%'><td></td></tr>");
		output.WriteLine("</table>");
	}

	private void SaveFileToPersonalSite()
	{
		bool flag = false;
		try
		{
			UserProfileManager userProfileManager = new UserProfileManager();
			UserProfile userProfile = null;
			userProfile = userProfileManager.GetUserProfile(bCreateIfNotExist: false);
			flag = ProfilePropertyLoader.GetPageProfile(Page)?.CheckEditPermission(userProfile) ?? false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4063618u, ULSCat.msoulscat_profileimagepicker_cs, ULSTraceLevel.High, "ProfileImagePicker.SaveFileToPersonalSite(): {0}.", ex);
			setErrorText((LocStringId)2098);
			return;
		}
		if (!flag)
		{
			setErrorText((LocStringId)3574);
			return;
		}
		HttpFileCollection files = HttpContext.Current.Request.Files;
		if (files.Count == 0 || files[0].ContentLength == 0)
		{
			setErrorText((LocStringId)1910);
			return;
		}
		HttpPostedFile httpPostedFile = files[0];
		if (!m_isFileAttachment && !IsFileFormatSupported(httpPostedFile))
		{
			setErrorText((LocStringId)8055);
			return;
		}
		int num = (m_isFeedAttachment ? MicroBlogLimits.MaxAttachmentSize : MaxBytes);
		if (httpPostedFile.ContentLength > num)
		{
			setErrorText((LocStringId)1911);
			return;
		}
		SPUtility.ValidateFormDigest();
		try
		{
			UserProfile profile = null;
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
			if (profilePropertyLoader != null)
			{
				profile = profilePropertyLoader.ProfileLoaded;
			}
			string fileNamePrefix = ((!m_isFeedAttachment) ? "temp_ABB55201" : (m_isFileAttachment ? "doc_TYO3591_" : "img_BRT1023_"));
			string[] array = new ProfileImageStore(profile).SaveUploadedFile((int)m_profileType, fileNamePrefix, m_isFeedAttachment, httpPostedFile.FileName, httpPostedFile.ContentLength, httpPostedFile.InputStream);
			if (array != null && array.Length > 0)
			{
				strFilePath = string.Join("|", array);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(897088101u, ULSCat.msoulscat_profileimagepicker_cs, ULSTraceLevel.High, "ProfileImagePicker.SaveFileToPersonalSite(): {0}.", ex2);
			setErrorText((LocStringId)1753);
		}
	}

	internal static void SetPersonalSiteLogo(string filePath, ProfileBase profile)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		UserProfile user = profile as UserProfile;
		if (user == null)
		{
			ULS.SendTraceTag(926021u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileImagePicture.SetPersonalSiteLogo: invoked with a non-user profile");
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			SPSite personalSite = user.PersonalSite;
			try
			{
				if (personalSite == null)
				{
					ULS.SendTraceTag(926022u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileImagePicture.SetPersonalSiteLogo: Personal Site does not exist");
				}
				else
				{
					if (string.IsNullOrEmpty(filePath))
					{
						filePath = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "siteicon.png");
					}
					SPWeb rootWeb = personalSite.RootWeb;
					Helpers.RunWithAllowUnsafeUpdates(rootWeb, delegate(SPWeb w)
					{
						w.SiteLogoUrl = UserProfileGlobal.GetSmallThumbnailUrl(filePath);
						w.Update();
					});
				}
			}
			finally
			{
				((IDisposable)personalSite)?.Dispose();
			}
		});
	}

	internal static bool IsFileFormatSupported(HttpPostedFile file)
	{
		string extension = Path.GetExtension(file.FileName);
		if (!extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".jpe", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	internal void setErrorText(LocStringId errorMessage)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			m_strErrorMsg = StringResourceManager.GetString(errorMessage);
		}
		else
		{
			ErrorControl.ErrorText = StringResourceManager.GetString(errorMessage);
		}
	}

	internal static void RemoveFile(string strFileName, ProfileBase objProfile)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		CodeToRunElevated val = null;
		UserProfile userProfile = objProfile as UserProfile;
		ProfileType profileType;
		if (userProfile != null)
		{
			profileType = ProfileType.User;
		}
		else if (objProfile is OrganizationProfile)
		{
			profileType = ProfileType.Organization;
		}
		else
		{
			if (!(objProfile is MemberGroup))
			{
				return;
			}
			profileType = ProfileType.Group;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			SafeSPFolderHandle safeSPFolderHandle = null;
			try
			{
				safeSPFolderHandle = UserProfileGlobal.GetOrCreatePictureFolder(new UserProfileManager().MySiteHostUrl, profileType, createIfNotFound: false);
				string text = strFileName;
				string text2 = strFileName.Replace("_MThumb", "_LThumb");
				string text3 = strFileName.Replace("_MThumb", "_SThumb");
				try
				{
					safeSPFolderHandle.Folder.Files.Delete(text2);
					safeSPFolderHandle.Folder.Files.Delete(text);
					safeSPFolderHandle.Folder.Files.Delete(text3);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(964127842u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileImagePicture.RemoveFile: Could not delete picture file: {0}.", ex);
				}
			}
			catch (DirectoryNotFoundException)
			{
			}
			finally
			{
				safeSPFolderHandle?.Dispose();
			}
		});
		if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos)
		{
			userProfile.UpdatePictureUrlAndTimestamp(string.Empty, isPlaceholderPicture: false, allowUnsafeUpdates: false);
		}
		if (userProfile == null)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				SPSite personalSite = userProfile.PersonalSite;
				try
				{
					if (personalSite != null)
					{
						bool allowUnsafeUpdates = personalSite.RootWeb.AllowUnsafeUpdates;
						personalSite.RootWeb.AllowUnsafeUpdates = true;
						personalSite.RootWeb.SiteLogoUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "siteicon.png");
						try
						{
							personalSite.RootWeb.Update();
							return;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1702443321u, ULSCat.msoulscat_profileimagepicker_cs, ULSTraceLevel.High, "ProfileImagePicker.RemoveFile(): {0}.", ex);
							return;
						}
						finally
						{
							personalSite.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				}
				finally
				{
					((IDisposable)personalSite)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	internal static void MakeTempUserPhotoPermanent(ref string fileUrl, ProfileBase profile)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (!IsPhotoUrlTemporary(fileUrl))
		{
			return;
		}
		if (profile.ProfileType != ProfileType.User)
		{
			ULS.SendTraceTag(926023u, ULSCat.msoulscat_profileimagepicker_cs, ULSTraceLevel.High, "ProfileImagePicker.MakeTempUserPhotoPermanent: profile not a user");
			return;
		}
		string tempPhotoMediumFileName = fileUrl;
		string permanentNameMedium = string.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			SafeSPFolderHandle safeSPFolderHandle = null;
			try
			{
				UserProfileManager userProfileManager = null;
				if (!(profile is UserProfile { UserProfileManager: var userProfileManager2 }))
				{
					throw new NotImplementedException();
				}
				safeSPFolderHandle = UserProfileGlobal.GetOrCreatePictureFolder(userProfileManager2.MySiteHostUrl, ProfileType.User, createIfNotFound: true);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(926024u, ULSCat.msoulscat_profileimagepicker_cs, ULSTraceLevel.High, "ProfileImagePicker.MakeTempUserPhotoPermanent: No picture folder");
				return;
			}
			using (safeSPFolderHandle)
			{
				permanentNameMedium = MoveFileToPermanentName(safeSPFolderHandle.Folder, tempPhotoMediumFileName);
				if (string.IsNullOrEmpty(permanentNameMedium))
				{
					ULS.SendTraceTag(926025u, ULSCat.msoulscat_profileimagepicker_cs, ULSTraceLevel.High, "ProfileImagePicker.MakeTempUserPhotoPermanent: temp file not found");
				}
				else
				{
					string tempFileUrl = tempPhotoMediumFileName.Replace("_MThumb", "_LThumb");
					MoveFileToPermanentName(safeSPFolderHandle.Folder, tempFileUrl);
					string tempFileUrl2 = tempPhotoMediumFileName.Replace("_MThumb", "_SThumb");
					MoveFileToPermanentName(safeSPFolderHandle.Folder, tempFileUrl2);
				}
			}
		});
		fileUrl = permanentNameMedium;
		if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos)
		{
			UserProfile userProfile = (UserProfile)profile;
			userProfile.UpdatePictureUrlAndTimestamp(fileUrl, isPlaceholderPicture: false, allowUnsafeUpdates: false);
		}
	}

	private static string MoveFileToPermanentName(SPFolder pictureFolder, string tempFileUrl)
	{
		try
		{
			string permanentUrl = string.Empty;
			Helpers.RunWithAllowUnsafeUpdates(pictureFolder.ParentWeb, delegate(SPWeb web)
			{
				SPFile file = web.GetFile(tempFileUrl);
				permanentUrl = RemoveTempFromUserPhotoName(tempFileUrl);
				file.MoveTo(permanentUrl, true);
			});
			return permanentUrl;
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
	}

	internal static string RemoveTempFromUserPhotoName(string fileName)
	{
		return fileName.Replace("temp_ABB55201", string.Empty);
	}

	internal static bool IsPhotoUrlTemporary(string pictureUrl)
	{
		return pictureUrl.Contains("temp_ABB55201");
	}
}

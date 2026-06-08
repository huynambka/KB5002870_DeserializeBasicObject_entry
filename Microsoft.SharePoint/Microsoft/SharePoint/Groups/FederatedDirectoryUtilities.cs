using System;
using System.Collections.Generic;
using System.Data.Services.Client;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Groups
{
	// Token: 0x02001ACA RID: 6858
	internal static class FederatedDirectoryUtilities
	{
		// Token: 0x170053EF RID: 21487
		// (get) Token: 0x060111CB RID: 70091 RVA: 0x006A11A0 File Offset: 0x0069F3A0
		internal static string ClaimProviderInternalName
		{
			get
			{
				return "FederatedDirectoryClaimProvider";
			}
		}

		// Token: 0x170053F0 RID: 21488
		// (get) Token: 0x060111CC RID: 70092 RVA: 0x006A11A7 File Offset: 0x0069F3A7
		internal static string UnifiedGroupClaimType
		{
			get
			{
				return SPClaimTypes.ModernGroupClaimType;
			}
		}

		// Token: 0x170053F1 RID: 21489
		// (get) Token: 0x060111CD RID: 70093 RVA: 0x006A11AE File Offset: 0x0069F3AE
		internal static string UnifiedGroupClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x170053F2 RID: 21490
		// (get) Token: 0x060111CE RID: 70094 RVA: 0x006A11B5 File Offset: 0x0069F3B5
		internal static string UnifiedGroupEntityType
		{
			get
			{
				return SPClaimEntityTypes.SecurityGroup;
			}
		}

		// Token: 0x060111CF RID: 70095 RVA: 0x006A11BC File Offset: 0x0069F3BC
		public static GroupRequestSchema GetGroupRequestSchema()
		{
			return new GroupRequestSchema
			{
				Properties = 
				{
					DirectoryObject.BuiltInSchema.Properties.DisplayName,
					DirectoryObject.BuiltInSchema.Properties.Alias,
					DirectoryObject.BuiltInSchema.Properties.Mail,
					"Description"
				}
			};
		}

		// Token: 0x060111D0 RID: 70096 RVA: 0x006A1230 File Offset: 0x0069F430
		internal static string[] GetGroupAdminEmails(Guid groupId, SPWeb web)
		{
			List<string> list = new List<string>();
			IEnumerable<User> enumerable = null;
			try
			{
				DirectorySession directorySession = new DirectorySession();
				Group group = directorySession.GetGroup(groupId, new GroupRequestSchema
				{
					Links = 
					{
						new LinkRequestSchema
						{
							Name = Group.BuiltInSchema.Links.Owners
						}
					}
				});
				UserRequestSchema userRequestSchema = new UserRequestSchema();
				userRequestSchema.Properties.Add(DirectoryObject.BuiltInSchema.Properties.PrincipalName);
				List<Guid> list2 = new List<Guid>();
				foreach (Link link in group.Owners)
				{
					list2.Add(link.TargetObjectId);
				}
				enumerable = directorySession.GetUsers(list2, userRequestSchema);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8185808U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("GetGroupAdminEmails: Unable to retrieve admin user ids: {0}", ex.ToString()));
				return new string[0];
			}
			bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
			try
			{
				web.AllowUnsafeUpdates = true;
				foreach (User user in enumerable)
				{
					string text = "[NameUnknown]";
					try
					{
						text = user.PrincipalName;
						SPUser spuser = web.EnsureUser(text);
						if (spuser != null)
						{
							if (!string.IsNullOrWhiteSpace(spuser.Email))
							{
								list.Add(spuser.Email);
							}
							else
							{
								ULS.SendTraceTag(8185809U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetGroupAdminEmails: No email address found for user: " + text);
							}
						}
						else
						{
							ULS.SendTraceTag(8185810U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetGroupAdminEmails: Could not retrieve user from web: " + text);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(8185811U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("GetGroupAdminEmails: Could not retrieve user from web: {0}. Exception: {1}", text, ex2.ToString()));
					}
				}
			}
			finally
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return list.ToArray();
		}

		// Token: 0x060111D1 RID: 70097 RVA: 0x006A1460 File Offset: 0x0069F660
		public static UserRequestSchema GetUserRequestSchema()
		{
			return new UserRequestSchema
			{
				Links = 
				{
					new LinkRequestSchema
					{
						Name = "Membership",
						Count = 1000,
						IncludeTotalCount = true
					},
					new LinkRequestSchema
					{
						Name = "Ownership",
						Count = 1000,
						IncludeTotalCount = true
					}
				}
			};
		}

		// Token: 0x060111D2 RID: 70098 RVA: 0x006A14D4 File Offset: 0x0069F6D4
		public static string AppendCorrelationId(string baseMessage)
		{
			string text = baseMessage ?? string.Empty;
			try
			{
				Guid guid = ULS.CorrelationGetVisibleID();
				if (string.IsNullOrEmpty(baseMessage))
				{
					ULS.SendTraceTag(6169885U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "AppendCorrelationId: Supplied string was null or empty.", new object[] { baseMessage ?? "Null" });
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0} Correlation ID: '{1}'", new object[]
				{
					baseMessage ?? string.Empty,
					guid.ToString()
				});
				ULS.SendTraceTag(6169886U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "AppendCorrelationId: Input: '{0}' Output: '{1}'.", new object[]
				{
					baseMessage ?? "Null",
					text
				});
			}
			catch (Exception ex)
			{
				text = baseMessage ?? string.Empty;
				ULS.SendTraceTag(6169887U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "AppendCorrelationId: Failure appending correlation ID. Exception: '{0}' Input: '{1}' Output: '{2}'.", new object[]
				{
					ex.ToString(),
					baseMessage ?? "Null",
					text
				});
			}
			return text;
		}

		// Token: 0x060111D3 RID: 70099 RVA: 0x006A15F0 File Offset: 0x0069F7F0
		internal static bool IsClaimResolvableByFederatedDirectoryClaimProvider(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(FederatedDirectoryUtilities.UnifiedGroupClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(FederatedDirectoryUtilities.UnifiedGroupClaimValueType, claim.ValueType))
			{
				string text = SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, FederatedDirectoryUtilities.ClaimProviderInternalName);
				flag = SPOriginalIssuers.Equals(text, claim.OriginalIssuer);
			}
			return flag;
		}

		// Token: 0x02001ACB RID: 6859
		internal class ErrorHandling
		{
			// Token: 0x060111D4 RID: 70100 RVA: 0x006A164C File Offset: 0x0069F84C
			internal static bool ShouldExceptionCauseEvent(Exception ex)
			{
				bool flag = false;
				try
				{
					if (ex == null)
					{
						ULS.SendTraceTag(7161417U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "ShouldExceptionCauseEvent: Supplied exception was null.");
					}
					else
					{
						string text = null;
						if (FederatedDirectoryUtilities.ErrorHandling.TryGetErrorMessageFromException(ex, out text))
						{
							string text2 = null;
							if (FederatedDirectoryUtilities.ErrorHandling.TryParseErrorCodeFromExceptionMessage(text, out text2))
							{
								flag = FederatedDirectoryUtilities.ErrorHandling.IsErrorCodeExceptional(text2);
								ULS.SendTraceTag(7161418U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "ShouldExceptionCauseEvent: Should emit: '{0}' Error code: '{1}'.", new object[]
								{
									flag.ToString(CultureInfo.InvariantCulture),
									text2
								});
							}
							else
							{
								ULS.SendTraceTag(7161419U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "ShouldExceptionCauseEvent: Failed to get error code from error message.");
							}
						}
						else
						{
							ULS.SendTraceTag(7161420U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "ShouldExceptionCauseEvent: Failed to get error message from exception.");
						}
					}
				}
				catch (Exception ex2)
				{
					flag = false;
					ULS.SendTraceTag(7161421U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "ShouldExceptionCauseEvent: Failure processing exception. Exception: '{0}' Input exception: '{1}'.", new object[]
					{
						ex2.ToString(),
						(ex == null) ? "Supplied exception was null" : ex.ToString()
					});
				}
				return flag;
			}

			// Token: 0x060111D5 RID: 70101 RVA: 0x006A1754 File Offset: 0x0069F954
			private static bool IsErrorCodeExceptional(string errorCode)
			{
				bool flag = false;
				if (string.IsNullOrEmpty(errorCode))
				{
					ULS.SendTraceTag(7161422U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsErrorCodeExceptional: Error code was null or empty.");
				}
				else if (string.Equals(errorCode, "Service_InternalServerError", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
				return flag;
			}

			// Token: 0x060111D6 RID: 70102 RVA: 0x006A1794 File Offset: 0x0069F994
			private static bool TryGetErrorMessageFromException(Exception ex, out string errorMessage)
			{
				bool flag = false;
				errorMessage = null;
				try
				{
					if (ex == null)
					{
						ULS.SendTraceTag(7161423U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryGetErrorMessageFromException: Supplied exception was null.");
					}
					else
					{
						global::System.Data.Services.Client.DataServiceQueryException ex2 = ex as global::System.Data.Services.Client.DataServiceQueryException;
						if (ex2 == null)
						{
							ULS.SendTraceTag(7161424U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryGetErrorMessageFromException: Supplied exception is not a DataServiceQueryException.");
						}
						else if (ex2.Response == null)
						{
							ULS.SendTraceTag(7161425U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryGetErrorMessageFromException: DataServiceQueryException has null response.");
						}
						else if (ex2.Response.Error == null)
						{
							ULS.SendTraceTag(7161426U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryGetErrorMessageFromException: DataServiceQueryException response has null error.");
						}
						else if (string.IsNullOrEmpty(ex2.Response.Error.Message))
						{
							ULS.SendTraceTag(7161427U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryGetErrorMessageFromException: DataServiceQueryException response error has null or empty message.");
						}
						else
						{
							ULS.SendTraceTag(7161428U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "TryGetErrorMessageFromException: DataServiceQueryException response error has a message. Message: '{0}'", new object[] { ex2.Response.Error.Message });
							errorMessage = ex2.Response.Error.Message;
							flag = true;
						}
					}
				}
				catch (Exception ex3)
				{
					flag = false;
					errorMessage = null;
					ULS.SendTraceTag(7161429U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryGetErrorMessageFromException: Failed to get message from exception due to exception. Input Exception: '{0}' Parsing exception: '{1}'", new object[]
					{
						ex.ToString(),
						ex3.ToString()
					});
				}
				return flag;
			}

			// Token: 0x060111D7 RID: 70103 RVA: 0x006A1900 File Offset: 0x0069FB00
			private static bool TryParseErrorCodeFromExceptionMessage(string errorFromException, out string errorCode)
			{
				bool flag = false;
				errorCode = null;
				try
				{
					if (string.IsNullOrEmpty(errorFromException))
					{
						ULS.SendTraceTag(7161430U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryParseErrorCodeFromExceptionMessage: Supplied error message was null or empty. Message: '{0}'", new object[] { errorFromException ?? "Null" });
					}
					else if (FederatedDirectoryUtilities.ErrorHandling.TryParseErrorCodeAsJson(errorFromException, out errorCode))
					{
						ULS.SendTraceTag(7161431U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "TryParseErrorCodeFromExceptionMessage: Got an error code parsing the message as JSON. Exception message: '{0}' Error code: '{1}'.", new object[] { errorFromException, errorCode });
						flag = true;
					}
					else if (FederatedDirectoryUtilities.ErrorHandling.TryParseErrorCodeAsXml(errorFromException, out errorCode))
					{
						ULS.SendTraceTag(7161432U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "TryParseErrorCodeFromExceptionMessage: Got an error code parsing the message as XML. Exception message: '{0}' Error code: '{1}'.", new object[] { errorFromException, errorCode });
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(7161433U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "TryParseErrorCodeFromExceptionMessage: Unable to parse error code from federated directory exception message. Exception message: '{0}'.", new object[] { errorFromException });
					}
				}
				catch (Exception ex)
				{
					flag = false;
					errorCode = null;
					ULS.SendTraceTag(7161434U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "TryParseErrorCodeFromExceptionMessage: Failed to parse error code from federated directory exception message with exception. Exception message: '{0}' Exception: '{1}'.", new object[]
					{
						errorFromException,
						ex.ToString()
					});
				}
				return flag;
			}

			// Token: 0x060111D8 RID: 70104 RVA: 0x006A1A28 File Offset: 0x0069FC28
			private static bool TryParseErrorCodeAsXml(string errorFromException, out string errorCode)
			{
				bool flag = false;
				errorCode = null;
				try
				{
					if (string.IsNullOrEmpty(errorFromException))
					{
						ULS.SendTraceTag(7161435U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryParseErrorCodeAsXml: Supplied error message was null or empty. Message: '{0}'", new object[] { errorFromException ?? "Null" });
					}
					else
					{
						using (StringReader stringReader = new StringReader(errorFromException))
						{
							using (XmlReader xmlReader = XmlReader.Create(stringReader))
							{
								if (xmlReader == null)
								{
									throw new InvalidOperationException("XmlReader was null.");
								}
								XDocument xdocument = XDocument.Load(xmlReader);
								if (xdocument == null)
								{
									throw new InvalidOperationException("XDocument.Load result was null.");
								}
								XName xname = XName.Get("code", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
								if (xname == null)
								{
									throw new InvalidOperationException("XName was null.");
								}
								ULS.SendTraceTag(7161436U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryParseErrorCodeAsXml: Finding element using XName. XName: '{0}'.", new object[] { xname.ToString() });
								XElement xelement = xdocument.Descendants(xname).FirstOrDefault<XElement>();
								if (xelement == null)
								{
									ULS.SendTraceTag(7161437U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryParseErrorCodeAsXml: XElement for XName was null. XName: '{0}'.", new object[] { xname.ToString() });
								}
								else if (string.IsNullOrEmpty(xelement.Value))
								{
									ULS.SendTraceTag(7161438U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "TryParseErrorCodeAsXml: DataServiceQueryException XML error code element was null or empty. Value: '{0}'.", new object[] { xelement.Value ?? "Null" });
								}
								else
								{
									ULS.SendTraceTag(7161439U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "TryParseErrorCodeAsXml: Parsed DataServiceQueryException XML error code element. Value: '{0}'.", new object[] { xelement.Value });
									errorCode = xelement.Value;
									flag = true;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					flag = false;
					errorCode = null;
					ULS.SendTraceTag(7161440U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "TryParseErrorCodeAsXml: Failed to parse error string as XML. Error string: '{0}' Exception: '{1}'.", new object[]
					{
						errorFromException,
						ex.ToString()
					});
				}
				return flag;
			}

			// Token: 0x060111D9 RID: 70105 RVA: 0x006A1C54 File Offset: 0x0069FE54
			private static bool TryParseErrorCodeAsJson(string errorFromException, out string errorCode)
			{
				bool flag = false;
				errorCode = null;
				try
				{
					if (string.IsNullOrEmpty(errorFromException))
					{
						ULS.SendTraceTag(7161441U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryParseErrorCodeAsJson: Supplied error message was null or empty. Message: '{0}'", new object[] { errorFromException ?? "Null" });
					}
					else
					{
						byte[] bytes = Encoding.Unicode.GetBytes(errorFromException);
						MemoryStream memoryStream = new MemoryStream(bytes);
						DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(FederatedDirectoryUtilities.ErrorHandling.ODataError));
						FederatedDirectoryUtilities.ErrorHandling.ODataError odataError = (FederatedDirectoryUtilities.ErrorHandling.ODataError)dataContractJsonSerializer.ReadObject(memoryStream);
						if (odataError == null)
						{
							ULS.SendTraceTag(7161442U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "TryParseErrorCodeAsJson: Could not deserialize error from JSON. Error string: '{0}'.", new object[] { errorFromException });
						}
						else if (odataError.Error == null)
						{
							ULS.SendTraceTag(7161443U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryParseErrorCodeAsJson: Error was null. Error string: '{0}'.", new object[] { errorFromException });
						}
						else if (string.IsNullOrEmpty(odataError.Error.Code))
						{
							ULS.SendTraceTag(7161472U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "TryParseErrorCodeAsJson: Error code was null or empty. Error string: '{0}' Error code: '{1}'.", new object[]
							{
								errorFromException,
								odataError.Error.Code ?? "Null"
							});
						}
						else
						{
							ULS.SendTraceTag(7161473U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "TryParseErrorCodeAsJson: Parsed error code from JSON. Error string: '{0}' Error code: '{1}'.", new object[]
							{
								errorFromException,
								odataError.Error.Code
							});
							errorCode = odataError.Error.Code;
							flag = true;
						}
					}
				}
				catch (Exception ex)
				{
					flag = false;
					errorCode = null;
					ULS.SendTraceTag(7161474U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "TryParseErrorCodeAsJson: Failed to parse error string as JSON. Error string: '{0}' Exception: '{1}'.", new object[]
					{
						errorFromException,
						ex.ToString()
					});
				}
				return flag;
			}

			// Token: 0x02001ACC RID: 6860
			[DataContract]
			private class ODataError
			{
				// Token: 0x170053F3 RID: 21491
				// (get) Token: 0x060111DB RID: 70107 RVA: 0x006A1E2C File Offset: 0x006A002C
				// (set) Token: 0x060111DC RID: 70108 RVA: 0x006A1E34 File Offset: 0x006A0034
				[DataMember(Name = "odata.error")]
				public FederatedDirectoryUtilities.ErrorHandling.Error Error { get; set; }
			}

			// Token: 0x02001ACD RID: 6861
			[DataContract]
			private class Error
			{
				// Token: 0x170053F4 RID: 21492
				// (get) Token: 0x060111DE RID: 70110 RVA: 0x006A1E45 File Offset: 0x006A0045
				// (set) Token: 0x060111DF RID: 70111 RVA: 0x006A1E4D File Offset: 0x006A004D
				[DataMember(Name = "code")]
				public string Code { get; set; }

				// Token: 0x170053F5 RID: 21493
				// (get) Token: 0x060111E0 RID: 70112 RVA: 0x006A1E56 File Offset: 0x006A0056
				// (set) Token: 0x060111E1 RID: 70113 RVA: 0x006A1E5E File Offset: 0x006A005E
				[DataMember(Name = "message")]
				public FederatedDirectoryUtilities.ErrorHandling.Message Message { get; set; }
			}

			// Token: 0x02001ACE RID: 6862
			[DataContract]
			private class Message
			{
				// Token: 0x170053F6 RID: 21494
				// (get) Token: 0x060111E3 RID: 70115 RVA: 0x006A1E6F File Offset: 0x006A006F
				// (set) Token: 0x060111E4 RID: 70116 RVA: 0x006A1E77 File Offset: 0x006A0077
				[DataMember(Name = "lang")]
				public string Language { get; set; }

				// Token: 0x170053F7 RID: 21495
				// (get) Token: 0x060111E5 RID: 70117 RVA: 0x006A1E80 File Offset: 0x006A0080
				// (set) Token: 0x060111E6 RID: 70118 RVA: 0x006A1E88 File Offset: 0x006A0088
				[DataMember(Name = "value")]
				public string Value { get; set; }
			}
		}
	}
}

using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200302B RID: 12331
	[PersistChildren(false)]
	[ParseChildren(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class XmlUrlDataSource : BaseXmlDataSource, IDataSource, ICloneable, ISSOProcessorProvider
	{
		// Token: 0x0601DDC1 RID: 122305 RVA: 0x00A4FE78 File Offset: 0x00A4E078
		object ICloneable.Clone()
		{
			XmlUrlDataSource xmlUrlDataSource = new XmlUrlDataSource();
			xmlUrlDataSource.CacheDuration = this.CacheDuration;
			xmlUrlDataSource.ErrorCacheDuration = this.ErrorCacheDuration;
			xmlUrlDataSource.CacheExpirationPolicy = this.CacheExpirationPolicy;
			xmlUrlDataSource.CacheKeyDependency = this.CacheKeyDependency;
			xmlUrlDataSource.EnableCaching = this.EnableCaching;
			xmlUrlDataSource.XPath = base.XPath;
			foreach (object obj in base.DataFileParameters)
			{
				Parameter parameter = (Parameter)obj;
				xmlUrlDataSource.DataFileParameters.Add(parameter);
			}
			xmlUrlDataSource.DeleteCommand = this.DeleteCommand;
			xmlUrlDataSource.InsertCommand = this.InsertCommand;
			xmlUrlDataSource.UpdateCommand = this.UpdateCommand;
			xmlUrlDataSource.SelectCommand = this.SelectCommand;
			xmlUrlDataSource.HttpMethod = this.HttpMethod;
			xmlUrlDataSource.AuthType = this.AuthType;
			xmlUrlDataSource.AuthUserName = this.AuthUserName;
			xmlUrlDataSource.AuthPassword = this.AuthPassword;
			foreach (object obj2 in this.SelectParameters)
			{
				Parameter parameter2 = (Parameter)obj2;
				xmlUrlDataSource.SelectParameters.Add(parameter2);
			}
			foreach (object obj3 in this.UpdateParameters)
			{
				Parameter parameter3 = (Parameter)obj3;
				xmlUrlDataSource.UpdateParameters.Add(parameter3);
			}
			foreach (object obj4 in this.InsertParameters)
			{
				Parameter parameter4 = (Parameter)obj4;
				xmlUrlDataSource.InsertParameters.Add(parameter4);
			}
			foreach (object obj5 in this.DeleteParameters)
			{
				Parameter parameter5 = (Parameter)obj5;
				xmlUrlDataSource.DeleteParameters.Add(parameter5);
			}
			return xmlUrlDataSource;
		}

		// Token: 0x1700998E RID: 39310
		// (get) Token: 0x0601DDC2 RID: 122306 RVA: 0x00A500E8 File Offset: 0x00A4E2E8
		// (set) Token: 0x0601DDC3 RID: 122307 RVA: 0x00A500F0 File Offset: 0x00A4E2F0
		public string DeleteCommand
		{
			get
			{
				return this._deleteCommand;
			}
			set
			{
				this._deleteCommand = value;
			}
		}

		// Token: 0x1700998F RID: 39311
		// (get) Token: 0x0601DDC4 RID: 122308 RVA: 0x00A500F9 File Offset: 0x00A4E2F9
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection DeleteParameters
		{
			get
			{
				if (this._deleteParameters == null)
				{
					this._deleteParameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._deleteParameters).TrackViewState();
					}
				}
				return this._deleteParameters;
			}
		}

		// Token: 0x17009990 RID: 39312
		// (get) Token: 0x0601DDC5 RID: 122309 RVA: 0x00A50127 File Offset: 0x00A4E327
		// (set) Token: 0x0601DDC6 RID: 122310 RVA: 0x00A5012F File Offset: 0x00A4E32F
		public string HttpMethod
		{
			get
			{
				return this._method;
			}
			set
			{
				if (string.Compare("GET", value) == 0 || string.Compare("POST", value) == 0)
				{
					this._method = value;
				}
			}
		}

		// Token: 0x17009991 RID: 39313
		// (get) Token: 0x0601DDC7 RID: 122311 RVA: 0x00A50152 File Offset: 0x00A4E352
		// (set) Token: 0x0601DDC8 RID: 122312 RVA: 0x00A5015A File Offset: 0x00A4E35A
		public string InsertCommand
		{
			get
			{
				return this._insertCommand;
			}
			set
			{
				this._insertCommand = value;
			}
		}

		// Token: 0x17009992 RID: 39314
		// (get) Token: 0x0601DDC9 RID: 122313 RVA: 0x00A50163 File Offset: 0x00A4E363
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection InsertParameters
		{
			get
			{
				if (this._insertParameters == null)
				{
					this._insertParameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._insertParameters).TrackViewState();
					}
				}
				return this._insertParameters;
			}
		}

		// Token: 0x17009993 RID: 39315
		// (get) Token: 0x0601DDCA RID: 122314 RVA: 0x00A50191 File Offset: 0x00A4E391
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this._methodParameters == null)
				{
					this._methodParameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._methodParameters).TrackViewState();
					}
				}
				return this._methodParameters;
			}
		}

		// Token: 0x17009994 RID: 39316
		// (get) Token: 0x0601DDCB RID: 122315 RVA: 0x00A501BF File Offset: 0x00A4E3BF
		// (set) Token: 0x0601DDCC RID: 122316 RVA: 0x00A501C7 File Offset: 0x00A4E3C7
		public string SelectCommand
		{
			get
			{
				return base.XmlDocPath;
			}
			set
			{
				base.XmlDocPath = value;
			}
		}

		// Token: 0x17009995 RID: 39317
		// (get) Token: 0x0601DDCD RID: 122317 RVA: 0x00A501D0 File Offset: 0x00A4E3D0
		// (set) Token: 0x0601DDCE RID: 122318 RVA: 0x00A501D8 File Offset: 0x00A4E3D8
		public string UpdateCommand
		{
			get
			{
				return this._updateCommand;
			}
			set
			{
				this._updateCommand = value;
			}
		}

		// Token: 0x17009996 RID: 39318
		// (get) Token: 0x0601DDCF RID: 122319 RVA: 0x00A501E1 File Offset: 0x00A4E3E1
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection UpdateParameters
		{
			get
			{
				if (this._updateParameters == null)
				{
					this._updateParameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._updateParameters).TrackViewState();
					}
				}
				return this._updateParameters;
			}
		}

		// Token: 0x17009997 RID: 39319
		// (get) Token: 0x0601DDD0 RID: 122320 RVA: 0x00A5020F File Offset: 0x00A4E40F
		// (set) Token: 0x0601DDD1 RID: 122321 RVA: 0x00A50217 File Offset: 0x00A4E417
		public string AuthType
		{
			get
			{
				return this._authType;
			}
			set
			{
				this._authType = value;
			}
		}

		// Token: 0x17009998 RID: 39320
		// (get) Token: 0x0601DDD2 RID: 122322 RVA: 0x00A50220 File Offset: 0x00A4E420
		// (set) Token: 0x0601DDD3 RID: 122323 RVA: 0x00A50228 File Offset: 0x00A4E428
		public string AuthUserName
		{
			get
			{
				return this._authName;
			}
			set
			{
				this._authName = value;
			}
		}

		// Token: 0x17009999 RID: 39321
		// (get) Token: 0x0601DDD4 RID: 122324 RVA: 0x00A50231 File Offset: 0x00A4E431
		// (set) Token: 0x0601DDD5 RID: 122325 RVA: 0x00A50239 File Offset: 0x00A4E439
		public string AuthPassword
		{
			get
			{
				return this._authPassword;
			}
			set
			{
				this._authPassword = value;
			}
		}

		// Token: 0x1700999A RID: 39322
		// (get) Token: 0x0601DDD6 RID: 122326 RVA: 0x00A50242 File Offset: 0x00A4E442
		protected override bool AppendUserNameToCacheKey
		{
			get
			{
				return this.AuthType != null && !this.AuthType.Equals("None");
			}
		}

		// Token: 0x0601DDD7 RID: 122327 RVA: 0x00A50264 File Offset: 0x00A4E464
		protected override string UseDataFileParameters()
		{
			if (base.DataFileParameters.Count == 0)
			{
				return base.XmlDocPath;
			}
			if (base.DataFileParameters.Count == 1)
			{
				IOrderedDictionary values = base.DataFileParameters.GetValues(this.Context, this);
				if (values == null)
				{
					return this.SelectCommand;
				}
				return (string)values[0];
			}
			else
			{
				if (base.DataFileParameters.Count > 1)
				{
					return string.Empty;
				}
				return string.Empty;
			}
		}

		// Token: 0x0601DDD8 RID: 122328 RVA: 0x00A502D6 File Offset: 0x00A4E4D6
		public void SetForSelect()
		{
			this._currentCollection = this.SelectParameters.GetValues(this.Context, this);
		}

		// Token: 0x0601DDD9 RID: 122329 RVA: 0x00A502F0 File Offset: 0x00A4E4F0
		internal void Insert(IOrderedDictionary values, XmlNamespaceManager manager)
		{
			if (values == null)
			{
				values = this.SetCurrentCollectionValues(this.InsertParameters);
			}
			this._currentCollection = values;
			base.Execute(this.InsertCommand);
		}

		// Token: 0x0601DDDA RID: 122330 RVA: 0x00A50317 File Offset: 0x00A4E517
		internal void Update(IOrderedDictionary values, XmlNamespaceManager manager)
		{
			if (values == null)
			{
				values = this.SetCurrentCollectionValues(this.UpdateParameters);
			}
			this._currentCollection = values;
			base.Execute(this.UpdateCommand);
		}

		// Token: 0x0601DDDB RID: 122331 RVA: 0x00A5033E File Offset: 0x00A4E53E
		internal void Delete(IOrderedDictionary values, XmlNamespaceManager manager)
		{
			if (values == null)
			{
				values = this.SetCurrentCollectionValues(this.DeleteParameters);
			}
			this._currentCollection = values;
			base.Execute(this.DeleteCommand);
		}

		// Token: 0x0601DDDC RID: 122332 RVA: 0x00A50365 File Offset: 0x00A4E565
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
		{
			return new XmlUrlHierarchicalDataSourceView(this, viewName);
		}

		// Token: 0x0601DDDD RID: 122333 RVA: 0x00A50370 File Offset: 0x00A4E570
		protected override string FetchData(string requestUrl)
		{
			string text = string.Empty;
			SPSite spsite = null;
			if (this._currentCollection == null)
			{
				this.SetForSelect();
			}
			string text2 = this.BuildArguments();
			if (this.HttpMethod == "GET" && !string.IsNullOrEmpty(text2))
			{
				requestUrl += "?";
				requestUrl += text2;
			}
			string text5;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(requestUrl), SPContext.Current);
				httpWebRequest.Timeout = BaseXmlDataSource.GetAdminSettings(out spsite).RequestTimeout * 1000;
				if (this.AuthType != null && this.AuthType.CompareTo("Basic") == 0)
				{
					string text3 = null;
					string text4 = this.AuthUserName;
					if (text4.IndexOf('\\') != -1)
					{
						string[] array = text4.Split(new char[] { '\\' });
						text3 = array[0];
						text4 = array[1];
					}
					NetworkCredential networkCredential;
					if (text3 == null)
					{
						networkCredential = new NetworkCredential(text4, this.AuthPassword);
					}
					else
					{
						networkCredential = new NetworkCredential(text4, this.AuthPassword, text3);
					}
					httpWebRequest.Credentials = networkCredential;
				}
				else if ((this.AuthType != null && this.AuthType.CompareTo("None") == 0) || !base.AllowAuthenticatedExternalDataSource())
				{
					httpWebRequest.UseDefaultCredentials = false;
				}
				else
				{
					httpWebRequest.UseDefaultCredentials = true;
				}
				httpWebRequest.Method = this.HttpMethod;
				if (this.HttpMethod == "POST")
				{
					httpWebRequest.ContentType = "application/x-www-form-urlencoded";
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					byte[] bytes = Encoding.UTF8.GetBytes(text2);
					httpWebRequest.ContentLength = (long)bytes.Length;
					Stream requestStream = httpWebRequest.GetRequestStream();
					requestStream.Write(bytes, 0, bytes.Length);
					requestStream.Close();
				}
				WebResponse response = httpWebRequest.GetResponse();
				Stream responseStream = response.GetResponseStream();
				int num = 4096;
				byte[] array2 = new byte[num];
				int num2 = 0;
				for (;;)
				{
					int num3 = responseStream.Read(array2, num2, num - num2);
					if (num3 == 0)
					{
						break;
					}
					num2 += num3;
					if (num2 == num)
					{
						num *= 2;
						byte[] array3 = new byte[num];
						array2.CopyTo(array3, 0);
						array2 = array3;
					}
				}
				responseStream.Close();
				MemoryStream memoryStream = new MemoryStream(array2, 0, num2);
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
				XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);
				XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), requestUrl);
				xmlTextReader.XmlResolver = xmlSecureResolver;
				XmlReader xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
				do
				{
					xmlReader.Read();
				}
				while (xmlReader.NodeType != XmlNodeType.Element);
				Encoding encoding = xmlTextReader.Encoding;
				xmlReader.Close();
				memoryStream = new MemoryStream(array2, 0, num2);
				StreamReader streamReader = ((encoding != null) ? new StreamReader(memoryStream, encoding) : new StreamReader(memoryStream));
				text = streamReader.ReadToEnd();
				streamReader.Close();
				text5 = text;
			}
			catch (WebException ex)
			{
				base.LastException = ex;
				text5 = string.Empty;
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Close();
				}
			}
			return text5;
		}

		// Token: 0x0601DDDE RID: 122334 RVA: 0x00A50678 File Offset: 0x00A4E878
		private string BuildArguments()
		{
			IOrderedDictionary currentCollection = this._currentCollection;
			StringBuilder stringBuilder = new StringBuilder();
			if (currentCollection != null)
			{
				foreach (object obj in currentCollection)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					object value = dictionaryEntry.Value;
					if (value != null)
					{
						stringBuilder.Append(Uri.EscapeDataString(text) + "=" + Uri.EscapeDataString(value.ToString()) + "&");
					}
					else
					{
						stringBuilder.Append(Uri.EscapeDataString(text) + "&");
					}
				}
				if (stringBuilder.Length == 0)
				{
					return null;
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601DDDF RID: 122335 RVA: 0x00A5075C File Offset: 0x00A4E95C
		private IOrderedDictionary SetCurrentCollectionValues(ParameterCollection parameters)
		{
			IOrderedDictionary values = parameters.GetValues(this.Context, this);
			IOrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				object obj2 = dictionaryEntry.Value;
				Parameter parameter = parameters[text];
				if (parameter != null)
				{
					TypeCode type = parameter.Type;
					if (type == TypeCode.DBNull)
					{
						obj2 = DBNull.Value;
					}
					else if (obj2 != null && type != TypeCode.Object)
					{
						obj2 = Convert.ChangeType(obj2, type, CultureInfo.CurrentCulture);
					}
				}
				string text2 = parameter.Name;
				int num = 1;
				while (orderedDictionary.Contains(text2))
				{
					text2 = parameter.Name + num.ToString(CultureInfo.InvariantCulture);
					num++;
				}
				orderedDictionary.Add(parameter.Name, obj2);
			}
			return orderedDictionary;
		}

		// Token: 0x0601DDE0 RID: 122336 RVA: 0x00A50868 File Offset: 0x00A4EA68
		public bool ProcessSSO(ref string domainName, ref string userName, ref string password)
		{
			try
			{
				string authType = this.AuthType;
				if (!string.IsNullOrEmpty(authType) && string.Compare(authType, 0, "sso:", 0, 4, false, CultureInfo.InvariantCulture) == 0)
				{
					string text = authType.Substring(4, authType.Length - 4);
					SsoHelper ssoHelper = new SsoHelper();
					string text2;
					string text3;
					bool ssoCredentials = ssoHelper.GetSsoCredentials(text, out text2, out text3);
					if (!ssoCredentials)
					{
						this.AuthUserName = text2;
						this.AuthPassword = text3;
					}
					else
					{
						string[] array = text2.ToString().Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length != 2)
						{
							return false;
						}
						domainName = array[0];
						userName = array[1];
						password = text3;
					}
					return ssoCredentials;
				}
			}
			catch (NeedSsoCredentialsException)
			{
				throw;
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x04019000 RID: 102400
		private string _method = "GET";

		// Token: 0x04019001 RID: 102401
		private ParameterCollection _methodParameters;

		// Token: 0x04019002 RID: 102402
		private ParameterCollection _insertParameters;

		// Token: 0x04019003 RID: 102403
		private ParameterCollection _updateParameters;

		// Token: 0x04019004 RID: 102404
		private ParameterCollection _deleteParameters;

		// Token: 0x04019005 RID: 102405
		private IOrderedDictionary _currentCollection;

		// Token: 0x04019006 RID: 102406
		private string _insertCommand;

		// Token: 0x04019007 RID: 102407
		private string _updateCommand;

		// Token: 0x04019008 RID: 102408
		private string _deleteCommand;

		// Token: 0x04019009 RID: 102409
		private string _authType;

		// Token: 0x0401900A RID: 102410
		private string _authName;

		// Token: 0x0401900B RID: 102411
		private string _authPassword;
	}
}

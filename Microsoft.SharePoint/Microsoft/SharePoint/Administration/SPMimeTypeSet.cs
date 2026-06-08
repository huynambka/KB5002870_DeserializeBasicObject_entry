using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200094C RID: 2380
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPMimeTypeSet : SPAutoSerializingObject, ICollection<string>, IEnumerable<string>, IEnumerable
	{
		// Token: 0x060062B3 RID: 25267 RVA: 0x002E5E9C File Offset: 0x002E409C
		public SPMimeTypeSet()
		{
			this.m_set = new SPCaseInsensitveStringHashSet();
		}

		// Token: 0x060062B4 RID: 25268 RVA: 0x002E5EAF File Offset: 0x002E40AF
		internal ICollection<string> AsReadOnly()
		{
			return new SPReadOnlyCollection<string>(this);
		}

		// Token: 0x060062B5 RID: 25269 RVA: 0x002E5EB7 File Offset: 0x002E40B7
		public virtual void Add(string contentType)
		{
			if (!SPMimeTypeSet.IsValidMimeType(contentType))
			{
				throw SPUtility.GetStandardArgumentException("contentType");
			}
			this.m_set.Add(contentType);
		}

		// Token: 0x060062B6 RID: 25270 RVA: 0x002E5ED9 File Offset: 0x002E40D9
		void ICollection<string>.CopyTo(string[] array, int arrayIndex)
		{
			this.m_set.CopyTo(array, arrayIndex);
		}

		// Token: 0x060062B7 RID: 25271 RVA: 0x002E5EE8 File Offset: 0x002E40E8
		void ICollection<string>.Clear()
		{
			this.m_set.Clear();
		}

		// Token: 0x060062B8 RID: 25272 RVA: 0x002E5EF5 File Offset: 0x002E40F5
		public virtual bool Contains(string s)
		{
			return this.m_set.Contains(s);
		}

		// Token: 0x060062B9 RID: 25273 RVA: 0x002E5F03 File Offset: 0x002E4103
		public virtual bool Remove(string s)
		{
			return this.m_set.Remove(s);
		}

		// Token: 0x060062BA RID: 25274 RVA: 0x002E5F14 File Offset: 0x002E4114
		IEnumerator IEnumerable.GetEnumerator()
		{
			IEnumerable set = this.m_set;
			return set.GetEnumerator();
		}

		// Token: 0x060062BB RID: 25275 RVA: 0x002E5F2E File Offset: 0x002E412E
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return this.m_set.GetEnumerator();
		}

		// Token: 0x17001BE5 RID: 7141
		// (get) Token: 0x060062BC RID: 25276 RVA: 0x002E5F40 File Offset: 0x002E4140
		bool ICollection<string>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001BE6 RID: 7142
		// (get) Token: 0x060062BD RID: 25277 RVA: 0x002E5F43 File Offset: 0x002E4143
		int ICollection<string>.Count
		{
			get
			{
				return this.m_set.Count;
			}
		}

		// Token: 0x060062BE RID: 25278 RVA: 0x002E5F50 File Offset: 0x002E4150
		internal static bool IsValidMimeType(string s)
		{
			return Regex.IsMatch(s, "^[\\x21-\\x7f-[()<>@,;:\\\\\"/\\[\\]?=]]+/[\\x21-\\x7f-[()<>@,;:\\\\\"/\\[\\]?=]]+$", RegexOptions.Compiled);
		}

		// Token: 0x060062BF RID: 25279 RVA: 0x002E5F60 File Offset: 0x002E4160
		internal static SPMimeTypeSet GetDefaultAllowedInlineDownloadedMimeTypes()
		{
			SPMimeTypeSet spmimeTypeSet = new SPMimeTypeSet();
			ICollection<string> collection = spmimeTypeSet;
			foreach (string text in new string[]
			{
				"application/directx", "application/envoy", "application/fractals", "application/internet-property-stream", "application/liquidmotion", "application/mac-binhex40", "application/ms-infopath.xml", "application/msaccess", "application/msword", "application/oda",
				"application/ogg", "application/oleobject", "application/onenote", "application/pdf", "application/pics-rules", "application/pkcs10", "application/pkcs7-mime", "application/pkcs7-signature", "application/pkix-crl", "application/postscript",
				"application/ppdf", "application/rtf", "application/set-payment-initiation", "application/set-registration-initiation", "application/streamingmedia", "application/vnd.fdf", "application/vnd.ms-excel", "application/vnd.ms-excel.12", "application/vnd.ms-excel.addin.12", "application/vnd.ms-excel.addin.macroEnabled.12",
				"application/vnd.ms-excel.binary.12", "application/vnd.ms-excel.macroEnabled.12", "application/vnd.ms-excel.macroEnabledTemplate.12", "application/vnd.ms-excel.sheet.binary.macroEnabled.12", "application/vnd.ms-excel.sheet.macroEnabled.12", "application/vnd.ms-excel.template.12", "application/vnd.ms-excel.template.macroEnabled.12", "application/vnd.ms-office.calx", "application/vnd.ms-officetheme", "application/vnd.ms-outlook",
				"application/vnd.ms-pki.certstore", "application/vnd.ms-pki.pko", "application/vnd.ms-pki.seccat", "application/vnd.ms-pki.stl", "application/vnd.ms-powerpoint", "application/vnd.ms-powerpoint.12", "application/vnd.ms-powerpoint.addin.12", "application/vnd.ms-powerpoint.addin.macroEnabled.12", "application/vnd.ms-powerpoint.macroEnabled.12", "application/vnd.ms-powerpoint.presentation.12",
				"application/vnd.ms-powerpoint.presentation.macroEnabled.12", "application/vnd.ms-powerpoint.show.12", "application/vnd.ms-powerpoint.show.macroEnabled.12", "application/vnd.ms-powerpoint.slide.macroEnabled.12", "application/vnd.ms-powerpoint.slideshow.macroEnabled.12", "application/vnd.ms-powerpoint.template.12", "application/vnd.ms-powerpoint.template.macroEnabled.12", "application/vnd.ms-project", "application/vnd.ms-visio.drawing", "application/vnd.ms-visio.drawing.macroEnabled",
				"application/vnd.ms-visio.stencil", "application/vnd.ms-visio.stencil.macroEnabled", "application/vnd.ms-visio.template", "application/vnd.ms-visio.template.macroEnabled", "application/vnd.ms-visio.viewer", "application/vnd.ms-word.document.12", "application/vnd.ms-word.document.macroEnabled.12", "application/vnd.ms-word.template.12", "application/vnd.ms-word.template.macroEnabled.12", "application/vnd.ms-works",
				"application/vnd.ms-xpsdocument", "application/vnd.oasis.opendocument.presentation", "application/vnd.oasis.opendocument.spreadsheet", "application/vnd.oasis.opendocument.text", "application/vnd.openxmlformats-officedocument.presentationml.presentation", "application/vnd.openxmlformats-officedocument.presentationml.slide", "application/vnd.openxmlformats-officedocument.presentationml.slideshow", "application/vnd.openxmlformats-officedocument.presentationml.template", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.openxmlformats-officedocument.spreadsheetml.template",
				"application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/vnd.openxmlformats-officedocument.wordprocessingml.template", "application/vnd.rn-realmedia", "application/vnd.visio", "application/vnd.visio.webdrawing", "application/winhlp", "application/x-bcpio", "application/x-compress", "application/x-cpio", "application/x-csh",
				"application/x-dvi", "application/x-gtar", "application/x-gzip", "application/x-hdf", "application/x-internet-signup", "application/x-iphone", "application/x-latex", "application/x-miva-compiled", "application/x-ms-application", "application/x-ms-manifest",
				"application/x-ms-reader", "application/x-ms-vsto", "application/x-ms-wmd", "application/x-ms-wmz", "application/x-msaccess", "application/x-mscardfile", "application/x-msclip", "application/x-msdownload", "application/x-msmediaview", "application/x-msmetafile",
				"application/x-msmoney", "application/x-mspublisher", "application/x-msschedule", "application/x-msterminal", "application/x-mswrite", "application/x-netcdf", "application/x-oleobject", "application/x-perfmon", "application/x-pkcs12", "application/x-pkcs7-certificates",
				"application/x-pkcs7-certreqresp", "application/x-sh", "application/x-shar", "application/x-shockwave-flash", "application/x-smaf", "application/x-stuffit", "application/x-sv4cpio", "application/x-sv4crc", "application/x-tar", "application/x-tcl",
				"application/x-tex", "application/x-texinfo", "application/x-troff", "application/x-troff-man", "application/x-troff-me", "application/x-troff-ms", "application/x-ustar", "application/x-wais-source", "application/x-x509-ca-cert", "audio/aiff",
				"audio/basic", "audio/mid", "audio/mpeg", "audio/ogg", "audio/wav", "audio/x-aiff", "audio/x-mpegurl", "audio/x-ms-wax", "audio/x-ms-wma", "audio/x-pn-realaudio",
				"audio/x-pn-realaudio-plugin", "audio/x-smd", "drawing/x-dwf", "image/bmp", "image/cis-cod", "image/gif", "image/ief", "image/jpeg", "image/pjpeg", "image/png",
				"image/tiff", "image/vnd.wap.wbmp", "image/x-cmu-raster", "image/x-cmx", "image/x-icon", "image/x-jg", "image/x-portable-anymap", "image/x-portable-bitmap", "image/x-portable-graymap", "image/x-portable-pixmap",
				"image/x-rgb", "image/x-xbitmap", "image/x-xpixmap", "image/x-xwindowdump", "message/rfc822", "text/calendar", "text/css", "text/dlm", "text/h323", "text/iuls",
				"text/plain", "text/richtext", "text/setext", "text/tab-separated-values", "text/x-component", "text/x-ms-iqy", "text/x-setext", "text/x-vcard", "video/mp4", "video/mpeg",
				"video/ogg", "video/quicktime", "video/webm", "video/x-ivf", "video/x-la-asf", "video/x-ms-wm", "video/x-ms-wmp", "video/x-ms-wmv", "video/x-ms-wmx", "video/x-ms-wvx",
				"video/x-msvideo", "video/x-sgi-movie"
			})
			{
				collection.Add(text);
			}
			return spmimeTypeSet;
		}

		// Token: 0x04003B06 RID: 15110
		[Persisted]
		private SPCaseInsensitveStringHashSet m_set;
	}
}

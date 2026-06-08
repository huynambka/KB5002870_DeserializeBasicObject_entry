using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class FormTemplateHost : FormTemplate
{
	private WeakReference _solution;

	private WeakReference _document;

	private XmlDocument _solutionManifest;

	private Solution Solution => (Solution)_solution.Target;

	private Document Document => (Document)_document.Target;

	public override XPathNavigator Manifest
	{
		get
		{
			if (_solutionManifest == null)
			{
				OMSecurityContext.ExecuteOMCall(Solution, SecurityLevel.Domain, delegate
				{
					_solutionManifest = Solution.CreateManifestInstanceForPublicOM();
				});
			}
			return XPathNavigatorHost.Wrap(_solutionManifest.DocumentElement.CreateNavigator(), Solution);
		}
	}

	public override Uri Uri
	{
		get
		{
			string solutionUri = null;
			OMSecurityContext.ExecuteOMCall(Solution, SecurityLevel.Domain, delegate
			{
				solutionUri = Document.HostInformation.AbsoluteSolutionLocation;
			});
			return new Uri(solutionUri);
		}
	}

	public override string Version
	{
		get
		{
			if (Solution.Information.Version == null)
			{
				return string.Empty;
			}
			return Solution.Information.Version;
		}
	}

	public override string CacheId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal FormTemplateHost(Document document)
	{
		_document = new WeakReference(document);
		_solution = new WeakReference(document.Solution);
	}

	public override Stream OpenFileFromPackage(string filename)
	{
		MemoryStream solutionFileStream = null;
		try
		{
			if (string.IsNullOrEmpty(filename))
			{
				string paramName = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMNullArgument);
				throw new ArgumentNullException(paramName);
			}
			if (filename.Equals("manifest.xsf", StringComparison.OrdinalIgnoreCase))
			{
				OMSecurityContext.ExecuteOMCall(Solution, SecurityLevel.Domain, delegate
				{
					solutionFileStream = new MemoryStream();
					Solution.CreateManifestInstanceForPublicOM().Save(solutionFileStream);
				});
			}
			else
			{
				if (!Solution.Files.ContainsKey(filename))
				{
					throw new FileNotFoundException();
				}
				OMSecurityContext.ExecuteOMCall(Solution, SecurityLevel.Domain, delegate
				{
					using Stream stream = Solution.Files[filename].ReadFile();
					if (stream is BlockedReadOnlyMemoryStream)
					{
						solutionFileStream = new MemoryStream((int)stream.Length);
					}
					else
					{
						solutionFileStream = new MemoryStream();
					}
					StreamUtils.CopyBinaryStream(stream, solutionFileStream);
					solutionFileStream.Seek(0L, SeekOrigin.Begin);
				});
			}
			if (solutionFileStream != null)
			{
				return new MemoryStream(solutionFileStream.GetBuffer(), 0, (int)solutionFileStream.Length, writable: false);
			}
		}
		finally
		{
			if (solutionFileStream != null)
			{
				solutionFileStream.Dispose();
			}
		}
		return null;
	}
}

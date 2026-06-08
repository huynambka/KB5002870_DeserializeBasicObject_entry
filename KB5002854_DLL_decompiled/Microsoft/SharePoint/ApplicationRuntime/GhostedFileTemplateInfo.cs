using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class GhostedFileTemplateInfo : TemplateInfo
{
	private SPLocalFileInfo _fileInfoGhosted;

	private byte _verGhostedPage;

	private bool _checkedUpgrade;

	private byte[] _upgradedContent;

	internal override string VirtualPathProviderCacheKeyPrefix => _fileInfoGhosted.VirtualPathProviderCacheKeyPrefix;

	internal override string TemplateUrl => _fileInfoGhosted.PhysicalPath;

	internal override string CacheKey => _fileInfoGhosted.CacheKey;

	internal override string Hash => _fileInfoGhosted.Hash;

	internal GhostedFileTemplateInfo(string physicalPath)
	{
		_fileInfoGhosted = SPLocalFileInfo.GetSPLocalFileInfo(physicalPath, useFallBackLogic: true);
		_verGhostedPage = _fileInfoGhosted.SetupPathVersion;
	}

	internal override Stream Open()
	{
		Stream result = null;
		Stream stream = null;
		bool flag = true;
		try
		{
			if (!_checkedUpgrade)
			{
				bool flag2 = TemplateUrl.EndsWith(".master", StringComparison.OrdinalIgnoreCase);
				if ((flag2 && 3 >= _verGhostedPage) || (!flag2 && 2 >= _verGhostedPage))
				{
					stream = _fileInfoGhosted.OpenRead();
					StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
					string pageText = streamReader.ReadToEnd();
					CompatibilityParser compatibilityParser = null;
					compatibilityParser = ((!flag2) ? new CompatibilityParser("71e9bce111e9429c", ghostedPage: true, pageText) : new MasterPageCompatibilityParser("71e9bce111e9429c", ghostedPage: true, pageText));
					if (compatibilityParser.RenderForCompat(out var updatedContent, out var _, out var _, showServerSideMarkup: false, showDiff: false))
					{
						_upgradedContent = Encoding.UTF8.GetBytes(updatedContent);
					}
					else
					{
						stream.Seek(0L, SeekOrigin.Begin);
					}
				}
				_checkedUpgrade = true;
			}
			if (_upgradedContent != null)
			{
				result = new MemoryStream(_upgradedContent, writable: false);
			}
			else if (stream != null)
			{
				result = stream;
				flag = false;
			}
			else
			{
				result = _fileInfoGhosted.OpenRead();
			}
		}
		catch
		{
			flag = true;
			throw;
		}
		finally
		{
			if (flag)
			{
				stream?.Close();
			}
		}
		return result;
	}
}

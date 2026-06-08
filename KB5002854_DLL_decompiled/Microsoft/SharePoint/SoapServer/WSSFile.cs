using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.SoapServer;

internal static class WSSFile
{
	public static bool FromSameSite(string url1, string url2)
	{
		return true;
	}

	public static bool ValidateName(string name)
	{
		char[] anyOf = new char[14]
		{
			'/', '\\', ':', '*', '?', '"', '<', '>', '|', '#',
			'\t', '{', '}', '%'
		};
		if (name.IndexOfAny(anyOf) > 0)
		{
			return false;
		}
		return true;
	}

	public static bool TryAccess(string url)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0017: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		SPSite val = null;
		SPWeb val2 = null;
		SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite val4 = new SPSite(url);
			val = val4;
			SPSite val5 = val4;
			try
			{
				SPWeb val6 = (val2 = val.OpenWeb());
				try
				{
					object obj = val2.GetObject(url);
					if (obj is SPFile || obj is SPListItem)
					{
						SPFile val7 = (SPFile)((!(obj is SPFile)) ? ((object)((SPListItem)obj).File) : ((object)(SPFile)obj));
						if (val7 == null || val7.Length == 0)
						{
							result = false;
						}
					}
					else
					{
						result = false;
					}
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		catch (Exception)
		{
			result = false;
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return result;
	}

	public static bool Create(string url, string name, bool bOverWrite)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		bool result = true;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb();
				try
				{
					object obj = val3.GetObject(url);
					byte[] array = new byte[0];
					if (obj is SPFolder)
					{
						SPFolder val4 = (SPFolder)obj;
						val4.Files.Add(name, array, bOverWrite);
					}
					else
					{
						result = false;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception)
		{
			result = false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public static bool AppendToFile(string url, string message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb();
				try
				{
					object obj = val3.GetObject(url);
					if (obj is SPFile || obj is SPListItem)
					{
						SPFile val4 = (SPFile)((!(obj is SPFile)) ? ((object)((SPListItem)obj).File) : ((object)(SPFile)obj));
						if (val4 != null)
						{
							byte[] bytes = val4.OpenBinary();
							UTF8Encoding uTF8Encoding = new UTF8Encoding();
							string text = uTF8Encoding.GetString(bytes);
							StringBuilder stringBuilder = new StringBuilder(text);
							if (text.Length > 0)
							{
								stringBuilder.AppendLine();
							}
							stringBuilder.Append(message);
							byte[] bytes2 = uTF8Encoding.GetBytes(stringBuilder.ToString());
							val4.SaveBinary(bytes2);
						}
						else
						{
							result = false;
						}
					}
					else
					{
						result = false;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception)
		{
			result = false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public static bool CopyTo(FileInfo fi, string url, bool bOverWrite)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		bool result = true;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb();
				try
				{
					object obj = val3.GetObject(url);
					if (obj is SPFolder)
					{
						using FileStream fileStream = fi.OpenRead();
						SPFolder val4 = (SPFolder)obj;
						val4.Files.Add(fi.Name, (Stream)fileStream, true);
					}
					else
					{
						result = false;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception)
		{
			result = false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public static bool CopyFrom(string url, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPSite val2 = new SPSite(url);
			try
			{
				SPWeb val3 = val2.OpenWeb();
				try
				{
					object obj = val3.GetObject(url);
					if (obj is SPFile || obj is SPListItem)
					{
						SPFile val4 = (SPFile)((!(obj is SPFile)) ? ((object)((SPListItem)obj).File) : ((object)(SPFile)obj));
						if (val4 != null)
						{
							using FileStream fileStream = File.Create(Path.Combine(path, val4.Name));
							using Stream stream = val4.OpenBinaryStream();
							byte[] buffer = new byte[10000];
							int num = 0;
							if (stream.Seek(0L, SeekOrigin.Begin) == 0)
							{
								while ((num = stream.Read(buffer, 0, 10000)) != 0)
								{
									fileStream.Write(buffer, 0, num);
								}
							}
						}
						else
						{
							result = false;
						}
					}
					else
					{
						result = false;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception)
		{
			result = false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public static string Combine(string parent, string child)
	{
		if (parent.EndsWith("/"))
		{
			return parent + child;
		}
		return parent + "/" + child;
	}
}

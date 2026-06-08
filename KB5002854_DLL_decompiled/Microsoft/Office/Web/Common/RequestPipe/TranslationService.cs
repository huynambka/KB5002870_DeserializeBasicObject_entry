using System;
using System.IO;
using System.Reflection;

namespace Microsoft.Office.Web.Common.RequestPipe;

public static class TranslationService
{
	public const string DllSettingName = "TranslationServiceDll";

	public const string ClassSettingName = "TranslationServiceClass";

	private static ITranslationService _service;

	public static int MaxSegmentLength
	{
		get
		{
			if (_service == null)
			{
				return 0;
			}
			return _service.MaxSegmentLength;
		}
	}

	static TranslationService()
	{
		if (Config.TryGetValue<string>("TranslationServiceDll", out var value) && Config.TryGetValue<string>("TranslationServiceClass", out var value2))
		{
			try
			{
				value = MsoSpAssemblyNames.GetStrongName(value);
				_service = (ITranslationService)Activator.CreateInstance(value, value2).Unwrap();
			}
			catch (TypeLoadException)
			{
			}
			catch (BadImageFormatException)
			{
			}
			catch (IOException)
			{
			}
			catch (MemberAccessException)
			{
			}
			catch (TargetInvocationException)
			{
			}
		}
	}

	public static IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object state)
	{
		if (_service == null)
		{
			throw new NotSupportedException();
		}
		return _service.BeginTranslate(sourceLanguage, targetLanguage, textSegment, callback, state);
	}

	public static string EndTranslate(IAsyncResult asyncResult)
	{
		if (_service == null)
		{
			throw new NotSupportedException();
		}
		return _service.EndTranslate(asyncResult);
	}
}

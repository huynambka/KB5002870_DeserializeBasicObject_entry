using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

public abstract class PJClientCallable<TTrackerType> : UpdateTrackerDispatcher<Guid, TTrackerType> where TTrackerType : IUpdateTracker, new()
{
	protected sealed class BypassDelegateCheckScope : IDisposable
	{
		private PJClientCallable _target;

		private bool _previous;

		public BypassDelegateCheckScope(PJClientCallable target)
		{
			_target = target;
			_previous = target._bypassDelegateCheck;
			target._bypassDelegateCheck = true;
		}

		public void Dispose()
		{
			if (_target != null)
			{
				_target._bypassDelegateCheck = _previous;
				_target = null;
			}
		}
	}

	private const string _formatScope = "ProjectServer CSOM: [ulsID = 0x{0:x8}] [caller = {1}]";

	protected const string _dtFormat = "yyyy-MM-dd";

	internal const int SecondsPerDurationUnit = 6;

	protected const double MillisecondsPerWorkUnit = 60.0;

	private Lazy<TextConverter> _converter;

	private bool _bypassDelegateCheck;

	protected PJContext Context => PJClientCallableContext.PJContext;

	protected TextConverter Converter => _converter.Value;

	protected static string CurrentMethod => CallingMethod;

	private static string CallingMethod
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			StackFrame stackFrame = new StackFrame(2, fNeedFileInfo: true);
			MethodBase method = stackFrame.GetMethod();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				method.ReflectedType.FullName,
				method.Name
			});
			string fileName = stackFrame.GetFileName();
			if (!string.IsNullOrWhiteSpace(fileName))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " in {0}@{1},{2}", new object[3]
				{
					fileName,
					stackFrame.GetFileLineNumber(),
					stackFrame.GetFileColumnNumber()
				});
			}
			return stringBuilder.ToString();
		}
	}

	internal Guid ClientId { get; set; }

	protected virtual DurationFormatType DurFmt => DurationFormatType.Days;

	protected virtual bool DurFmtIsEst => false;

	protected override Guid UpdateTrackingId => ClientId;

	protected PJClientCallable()
		: this((TextConverter)null)
	{
	}

	internal PJClientCallable(TextConverter overrideConverter)
	{
		PJClientCallable<TTrackerType> pJClientCallable = this;
		if (overrideConverter != null)
		{
			_converter = new Lazy<TextConverter>(() => overrideConverter);
			return;
		}
		string cachePrefix = string.Format(CultureInfo.InvariantCulture, "Converter_{0}_", new object[1] { GetType().Name });
		_converter = RetrieveInstancePerRequest(cachePrefix, delegate
		{
			TextConverter textConverter = new TextConverter(Context);
			ConfigureConverter(textConverter);
			return textConverter;
		});
	}

	protected virtual void ConfigureConverter(TextConverter converter)
	{
		string currency = CallPSITag(1872910u, (PSI psi) => psi.AdminWebService.GetServerCurrency());
		converter.SetCurrency(currency);
		converter.Cost.MultiplierEnabled = false;
		converter.Number.DecimalDigits = 6;
	}

	protected string EncodeEtag(string salt, string version)
	{
		string s = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2] { salt, version });
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
	}

	internal bool TryGetRevisionToken(string etag, out string revisionToken)
	{
		revisionToken = string.Empty;
		string[] array;
		try
		{
			array = Encoding.UTF8.GetString(Convert.FromBase64String(etag)).Split(';');
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(21547015u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Change token is null");
			return false;
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(21547016u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Change token is invalid");
			return false;
		}
		if (array.Count() == 2)
		{
			revisionToken = array[1];
			return true;
		}
		return false;
	}

	internal PJClientCallableException GetPJClientCallableExceptionWithCustomMessage(PSErrorID error, string tokenName, params object[] tokenArgs)
	{
		string text = PSResourceManager.PSI.GetString(tokenName, Context.LanguageCulture);
		string message = ((tokenArgs == null || tokenArgs.Length == 0) ? text : string.Format(text, tokenArgs));
		return new PJClientCallableException(error, message);
	}

	private static string GetScopeName(uint ulsID, string caller)
	{
		return string.Format(CultureInfo.InvariantCulture, "ProjectServer CSOM: [ulsID = 0x{0:x8}] [caller = {1}]", new object[2] { ulsID, caller });
	}

	protected TResult CallPSI<TResult>(Func<PSI, TResult> body)
	{
		return CallPSI(CallingMethod, body);
	}

	protected TResult CallPSI<TResult>(Func<PSI, TResult> body, Action<PSI, PSClientError> onError)
	{
		return CallPSI(CallingMethod, body, onError);
	}

	protected void CallPSI(Action<PSI> body)
	{
		CallPSI(CallingMethod, body);
	}

	protected void CallPSI(Action<PSI> body, Action<PSI, PSClientError> onError)
	{
		CallPSI(CallingMethod, body, onError);
	}

	protected TResult CallPSI<TResult>(string caller, Func<PSI, TResult> body)
	{
		return CallPSITag(0u, caller, body);
	}

	protected TResult CallPSI<TResult>(string caller, Func<PSI, TResult> body, Action<PSI, PSClientError> onError)
	{
		return CallPSITag(0u, caller, body, onError);
	}

	protected void CallPSI(string caller, Action<PSI> body)
	{
		CallPSITag(0u, caller, body);
	}

	protected void CallPSI(string caller, Action<PSI> body, Action<PSI, PSClientError> onError)
	{
		CallPSITag(0u, caller, body, onError);
	}

	protected TResult CallPSITag<TResult>(uint ulsID, Func<PSI, TResult> body)
	{
		return CallPSITag(ulsID, CallingMethod, body);
	}

	protected TResult CallPSITag<TResult>(uint ulsID, Func<PSI, TResult> body, Action<PSI, PSClientError> onError)
	{
		return CallPSITag(ulsID, CallingMethod, body, onError);
	}

	protected void CallPSITag(uint ulsID, Action<PSI> body)
	{
		CallPSITag(ulsID, CallingMethod, body);
	}

	protected void CallPSITag(uint ulsID, Action<PSI> body, Action<PSI, PSClientError> onError)
	{
		CallPSITag(ulsID, CallingMethod, body, onError);
	}

	protected TResult CallPSITag<TResult>(uint ulsID, string caller, Func<PSI, TResult> body)
	{
		return CallPSITag(ulsID, caller, body, null);
	}

	protected TResult CallPSITag<TResult>(uint ulsID, string caller, Func<PSI, TResult> body, Action<PSI, PSClientError> onError)
	{
		HandleDelegation();
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			return Context.TryPSITag(ulsID, GetScopeName(ulsID, caller), body, delegate(PSI psi, PSClientError err)
			{
				HandleCallPSIErrors(psi, err, onError);
			}, () => true);
		}
	}

	protected void CallPSITag(uint ulsID, string caller, Action<PSI> body)
	{
		CallPSITag(ulsID, caller, body, null);
	}

	protected void CallPSITag(uint ulsID, string caller, Action<PSI> body, Action<PSI, PSClientError> onError)
	{
		HandleDelegation();
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			Context.TryPSITag(ulsID, GetScopeName(ulsID, caller), body, delegate(PSI psi, PSClientError err)
			{
				HandleCallPSIErrors(psi, err, onError);
			}, () => true);
		}
	}

	private void HandleDelegation()
	{
		if (Context.IsDelegate)
		{
			if (!_bypassDelegateCheck && (AppPermission.CurrentRequest == null || !AppPermission.Check(AppPermissions.Scope.EnterpriseResources, AppPermissions.Right.BypassDelegate)))
			{
				throw new PJClientCallableException(PSErrorID.CSOMDelegationNotSupported);
			}
			Context.RemoveDelegation();
		}
	}

	private void HandleCallPSIErrors(PSI psi, PSClientError err, Action<PSI, PSClientError> onError)
	{
		onError?.Invoke(psi, err);
		if (err.HasErrors)
		{
			PSErrorInfo[] allErrors = err.GetAllErrors();
			ULS.SendTraceTag(24663502u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "List of errors found while calling PSI: {0}", string.Join(" ", allErrors.Select((PSErrorInfo e) => e.ErrId).ToString()));
			throw new PJClientCallableException(allErrors[0]);
		}
	}

	protected static Lazy<TInstance> RetrieveInstancePerRequest<TInstance>(string cachePrefix, Func<TInstance> valueFactory)
	{
		Lazy<TInstance> lazy = null;
		IDictionary cache = PJClientCallableContext.Cache;
		lock (cache)
		{
			string key = cachePrefix + typeof(TInstance).Name;
			if (cache.Contains(key))
			{
				lazy = cache[key] as Lazy<TInstance>;
			}
			else
			{
				lazy = new Lazy<TInstance>(valueFactory);
				cache.Add(key, lazy);
			}
		}
		return lazy;
	}

	protected static Lazy<TInstance> RetrieveInstancePerRequest<TInstance>(Func<TInstance> valueFactory) where TInstance : PJClientCallable
	{
		return RetrieveInstancePerRequest("Instance_", valueFactory);
	}

	internal static string MergeIds(params object[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			throw new ArgumentNullException("ids");
		}
		string[] array = new string[ids.Length];
		for (int i = 0; i < ids.Length; i++)
		{
			if (ids[i] is Type)
			{
				array[i] = ((Type)ids[i]).FullName;
				continue;
			}
			if (ids[i] is Guid)
			{
				array[i] = ((Guid)ids[i]).ToString(null, CultureInfo.InvariantCulture);
				continue;
			}
			if (ids[i] is DateTime)
			{
				array[i] = DateToString((DateTime)ids[i]);
				continue;
			}
			if (ids[i] is int)
			{
				array[i] = ((int)ids[i]).ToString(CultureInfo.InvariantCulture);
				continue;
			}
			if (ids[i] is byte)
			{
				array[i] = ((byte)ids[i]).ToString(CultureInfo.InvariantCulture);
				continue;
			}
			if (ids[i] is string)
			{
				array[i] = MergeIds(SplitIds((string)ids[i]));
				continue;
			}
			if (ids[i] is bool)
			{
				array[i] = ids[i].ToString();
				continue;
			}
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unsupported ID type: {0}", new object[1] { ids[i].GetType() }));
		}
		return string.Join(":", array);
	}

	internal static object[] SplitIds(string objectId)
	{
		string[] array = objectId.Split(':');
		object[] array2 = new object[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (Guid.TryParse(array[i], out var result))
			{
				array2[i] = result;
				continue;
			}
			if (TryParseDate(array[i], out var result2))
			{
				array2[i] = result2;
				continue;
			}
			if (int.TryParse(array[i], out var result3))
			{
				array2[i] = result3;
				continue;
			}
			if (bool.TryParse(array[i], out var result4))
			{
				array2[i] = result4;
				continue;
			}
			try
			{
				Type type = Type.GetType(array[i]);
				if (type != null)
				{
					array2[i] = type;
					continue;
				}
			}
			catch
			{
			}
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unsupported ID type: {0}", new object[1] { array[i] }));
		}
		return array2;
	}

	internal static object[] PartiallySplitIds(string objectId, int idsToSeparate)
	{
		object[] array = SplitIds(objectId);
		int num = array.Length - idsToSeparate;
		if (num == 0)
		{
			return array;
		}
		if (num < 0)
		{
			PJClientCallableException ex = new PJClientCallableException(PSErrorID.GeneralUnhandledException);
			ULS.SendExceptionTag(21008649u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Attempting to split objectId '{0}' into {1} ids, but found only {2} in the objectId", objectId, idsToSeparate, array.Length);
			throw ex;
		}
		string text = MergeIds(array.Take(num).ToArray());
		object[] array2 = new object[idsToSeparate + 1];
		array2[0] = text;
		int num2 = num - 1;
		for (int i = 1; i <= idsToSeparate; i++)
		{
			array2[i] = array[num2 + i];
		}
		return array2;
	}

	internal static TId[] SplitIds<TId>(string objectId)
	{
		object[] source = SplitIds(objectId);
		object obj = source.FirstOrDefault((object obj2) => !(obj2 is TId));
		if (obj != null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unexpected ID type: {0} (value: {1})", new object[2]
			{
				obj.GetType(),
				obj
			}), "objectId");
		}
		return source.Cast<TId>().ToArray();
	}

	internal static ClientCallableObjectFactory GetObjectFactoryForType(Type type)
	{
		ClientCallableTypeAttribute customAttribute = type.GetCustomAttribute<ClientCallableTypeAttribute>();
		if (customAttribute == null)
		{
			throw new ArgumentException($"Type {type.Name} is not a ClientCallableType", "type");
		}
		if (customAttribute.FactoryType == null)
		{
			throw new ArgumentException($"Type {type.Name} is missing a value for ClientCallableType.FactoryType.", "type");
		}
		if (!customAttribute.FactoryType.IsSubclassOf(typeof(ClientCallableObjectFactory)))
		{
			throw new InvalidOperationException($"Type {type.Name} uses FactoryType {customAttribute.FactoryType.Name} which does not inherit from ClientCallableObjectFactory.");
		}
		return (ClientCallableObjectFactory)Activator.CreateInstance(customAttribute.FactoryType);
	}

	internal static string DateToString(DateTime value)
	{
		return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}

	internal static bool TryParseDate(string value, out DateTime result)
	{
		return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result);
	}

	protected IDuration CreateDuration(int value, bool clearEstimated)
	{
		DurationFormatType durationFormatType = DurFmt;
		if (clearEstimated)
		{
			durationFormatType &= (DurationFormatType)(-33);
		}
		else if (DurFmtIsEst)
		{
			durationFormatType |= DurationFormatType.EstimatedFlag;
		}
		return DurationConverter.CreateDuration(value, durationFormatType);
	}

	protected string FormatDuration(IDuration duration)
	{
		if (duration != null)
		{
			return Converter.Duration.ToString(duration);
		}
		return null;
	}

	protected bool TryParseDuration(string value, out IDuration duration)
	{
		if (string.IsNullOrWhiteSpace(value) || !Converter.Duration.TryParse(value, out duration))
		{
			duration = null;
			return false;
		}
		return true;
	}

	protected string FormatWork(IWork work)
	{
		if (work != null)
		{
			return Converter.Work.ToString(work);
		}
		return null;
	}

	protected bool TryParseWork(string value, out IWork work)
	{
		if (string.IsNullOrWhiteSpace(value) || !Converter.Work.TryParse(value, out work))
		{
			work = null;
			return false;
		}
		return true;
	}

	protected void AddPropertyUpdate(string propertyName)
	{
		AddUpdate(new PropertyUpdate
		{
			PropertyName = propertyName
		});
	}

	protected void AddPropertyUpdate<TPropType>(string propertyName, TPropType newValue)
	{
		AddUpdate(new PropertyUpdate<TPropType>
		{
			PropertyName = propertyName,
			NewValue = newValue
		});
	}

	protected void AddPropertyUpdate<TPropType>(string propertyName, TPropType oldValue, TPropType newValue)
	{
		AddUpdate(new PropertyDeltaUpdate<TPropType>
		{
			PropertyName = propertyName,
			OldValue = oldValue,
			NewValue = newValue
		});
	}
}
public abstract class PJClientCallable : PJClientCallable<UpdateTracker>
{
	protected PJClientCallable()
		: this(null)
	{
	}

	internal PJClientCallable(TextConverter overrideConverter)
		: base(overrideConverter)
	{
	}
}

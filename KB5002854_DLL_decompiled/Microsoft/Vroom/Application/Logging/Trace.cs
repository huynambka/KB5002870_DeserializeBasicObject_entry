using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Extensions;

namespace Microsoft.Vroom.Application.Logging;

internal class Trace : ITrace, IDisposable
{
	private const string StartMessageFormat = "[{0} Started]";

	private const string EndMessageFormat = "[{0} {1} in {2:#,0.000}ms] {3}";

	private const string ErrorMessageFormat = "[Exception] {0}";

	private readonly IVroomULS vroomULS;

	private List<Tuple<string, object>> parameters = new List<Tuple<string, object>>();

	private object paramLock = new object();

	private SuccessType successType;

	private Stopwatch stopwatch = new Stopwatch();

	private bool isDisposed;

	private string tagId;

	public string Name { get; private set; }

	public TimeSpan Duration => TimeSpan.FromTicks(stopwatch.ElapsedTicks);

	public Trace(string traceName, IVroomULS vroomULS)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)traceName, "traceName");
		ObjectExtensions.ThrowIfArgumentNull((object)vroomULS, "vroomULS");
		Name = traceName;
		this.vroomULS = vroomULS;
	}

	public ITrace ID(string tagId)
	{
		this.tagId = tagId;
		return StartTrace();
	}

	public void Dispose()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (isDisposed)
		{
			return;
		}
		isDisposed = true;
		stopwatch.Stop();
		string message = null;
		if ((int)successType == 1 || (int)successType == 0)
		{
			string text = string.Empty;
			lock (paramLock)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Tuple<string, object> parameter in parameters)
				{
					stringBuilder.Append($",{parameter.Item1}={parameter.Item2}");
				}
				text = stringBuilder.ToString();
			}
			text.Trim(',');
			message = $"[{Name} {EnumExtensions.ToStringFast(successType)} in {(float)stopwatch.ElapsedTicks / 10000f:#,0.000}ms] {text}";
		}
		vroomULS.SendTraceTag(tagId, message, (ULSTraceLevel)50);
	}

	public void AddParameter(string parameterName, object parameterValue)
	{
		lock (paramLock)
		{
			parameters.Add(Tuple.Create(parameterName, parameterValue));
		}
	}

	public void RecordException(Exception ex)
	{
		vroomULS.SendTraceTag(tagId, $"[Exception] {ex.ToString()}", (ULSTraceLevel)10);
	}

	[Obsolete("AddToFilename does not do anything for SPO.")]
	public void AddToFilename(string value)
	{
	}

	public void Success(SuccessType successType = (SuccessType)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		this.successType = successType;
		Dispose();
	}

	private ITrace StartTrace()
	{
		vroomULS.SendTraceTag(tagId, $"[{Name} Started]", (ULSTraceLevel)100);
		stopwatch.Start();
		return (ITrace)(object)this;
	}
}

using System;
using System.Text.RegularExpressions;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Exceptions;

namespace Microsoft.Vroom.Helpers;

internal class OrderByCondition : IComparable<OrderByCondition>
{
	private static readonly Regex OrderByRegex = new Regex("([a-zA-z]+/)?([a-zA-z]+)( desc)?", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex OrderByRegexKilled = new Regex("([a-zA-z]+/)?([a-zA-z]+)( desc)?", RegexOptions.Compiled);

	internal string CVT { get; private set; }

	internal string Property { get; private set; }

	internal string FullPropertyName { get; private set; }

	internal bool IsDescending { get; private set; }

	internal bool IsFilter { get; private set; }

	internal string InputCondition { get; private set; }

	internal int Position { get; private set; }

	internal OrderByCondition(string inputCondition, int position, TaskManagerErrorData errorData)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		ObjectExtensions.ThrowIfArgumentNull((object)inputCondition, "inputCondition");
		if (inputCondition.StartsWith("(") && inputCondition.EndsWith(")"))
		{
			IsFilter = true;
			IsDescending = true;
		}
		else
		{
			GroupCollection groups = Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", OrderByRegex, OrderByRegexKilled).Match(inputCondition)
				.Groups;
			if (groups.Count != 4)
			{
				errorData.ErrorCode = "OrderByClauseIncorrectlyFormatted";
				string text = $"OrderBy clause {inputCondition} is not formatted correctly.";
				errorData.AppendToErrorInfo(text);
				throw new InvalidRequestVroomException((ErrorType)1, text);
			}
			string value = groups[1].Value;
			if (!string.IsNullOrEmpty(value))
			{
				CVT = value.Substring(0, value.Length - 1);
			}
			Property = groups[2].Value;
			IsDescending = groups[3].Value != null;
		}
		InputCondition = inputCondition;
		Position = position;
	}

	public override bool Equals(object obj)
	{
		if (obj is OrderByCondition orderByCondition)
		{
			return InputCondition.Equals(orderByCondition.InputCondition);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return InputCondition.GetHashCode();
	}

	public int CompareTo(OrderByCondition other)
	{
		if (Equals(other))
		{
			return 0;
		}
		return Position.CompareTo(other.Position);
	}
}

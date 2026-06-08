using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class ValidationError
{
	public string ObjectId { get; private set; }

	public string ErrorId { get; private set; }

	public string ErrorMessage { get; private set; }

	public ValidationError(string objectId, string errorId, string message)
	{
		if (string.IsNullOrEmpty(objectId))
		{
			throw new ArgumentNullException("objectId");
		}
		if (string.IsNullOrEmpty(errorId))
		{
			throw new ArgumentNullException("errorId");
		}
		if (string.IsNullOrEmpty(message))
		{
			throw new ArgumentNullException("message");
		}
		ObjectId = objectId;
		ErrorId = errorId;
		ErrorMessage = message;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}]: {1} => {2}", new object[3] { ErrorId, ObjectId, ErrorMessage });
	}

	public override bool Equals(object obj)
	{
		ValidationError validationError = obj as ValidationError;
		if (object.ReferenceEquals(obj, null))
		{
			return false;
		}
		if (validationError.ObjectId.Equals(ObjectId))
		{
			return validationError.ErrorId.Equals(ErrorId);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}
}

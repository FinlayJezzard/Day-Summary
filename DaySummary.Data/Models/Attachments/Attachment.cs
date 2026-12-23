// <copyright file="Attachment.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models.Attachments
{
    /// <summary>
    /// Represents an attachment associated with a specific entity in the database, containing information about the file and its relationship to the entity.
    /// </summary>
    public class Attachment : AuditableEntry
    {
        /// <summary>
        /// Gets or sets the name of the table in the database that the attachment is associated with.
        /// </summary>
        required public string EntityTableName { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the entity that the attachment is associated with.
        /// </summary>
        public Guid EntityId { get; set; }

        /// <summary>
        /// Gets or sets the name of the file associated with the attachment.
        /// </summary>
        required public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the file path where the attachment is stored.
        /// </summary>
        required public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the MIME type of the attachment, indicating the type of file (e.g., image/jpeg, application/pdf).
        /// </summary>
        required public string MimeType { get; set; }
    }
}

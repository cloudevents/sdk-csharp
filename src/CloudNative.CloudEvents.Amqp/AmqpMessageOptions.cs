// Copyright (c) Cloud Native Foundation.
// Licensed under the Apache 2.0 license.
// See LICENSE file in the project root for full license information.

namespace CloudNative.CloudEvents.Amqp;

/// <summary>
/// Options for converting a <see cref="CloudEvent"/> to an AMQP message.
/// </summary>
public sealed class AmqpMessageOptions
{
    /// <summary>
    /// Whether integer attributes are written to the application properties as AMQP <c>long</c> values, which is
    /// how the CloudEvents AMQP binding maps them. The default is <c>false</c>, which writes AMQP <c>int</c> values.
    /// Versions of this SDK up to and including 2.9.0 can't read integer attributes written as <c>long</c>.
    /// </summary>
    public bool WriteIntegersAsLong { get; set; }
}

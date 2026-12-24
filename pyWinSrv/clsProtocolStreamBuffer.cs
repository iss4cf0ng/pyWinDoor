using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pyWinSrv
{
    internal sealed class clsProtocolStreamBuffer
    {
        private byte[] _buffer = new byte[8192];
        private int _count = 0;

        /// <summary>
        /// Append packet
        /// </summary>
        /// <param name="incoming"></param>
        public void Append(ReadOnlySpan<byte> incoming)
        {
            if (incoming.IsEmpty)
                return;

            int required = _count + incoming.Length;
            if (required > _buffer.Length)
            {
                int newSize = Math.Max(_buffer.Length * 2, required);
                Array.Resize(ref _buffer, newSize);
            }

            incoming.CopyTo(_buffer.AsSpan(_count));
            _count += incoming.Length;
        }

        /// <summary>
        /// Dequeue packet
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public bool TryDequeuePacket(out clsEZProtocol? packet)
        {
            if (!clsEZProtocol.TryParse(_buffer.AsSpan(0, _count), out packet, out int consumed))
                return false;

            int remaining = _count - consumed;
            if (remaining > 0)
            {
                Buffer.BlockCopy(_buffer, consumed, _buffer, 0, remaining);
            }

            _count = remaining;

            return true;
        }
    }
}

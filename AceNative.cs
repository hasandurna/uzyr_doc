using System;
using System.Runtime.InteropServices;

// AceNative.cs
// Purpose: Contains all DLL imports for the C++ wrapper DLL (Ax1553Wrapper.dll) interfacing with aceXtreme SDK.
// This acts as the core hardware interface layer for MIL-STD-1553 operations (BC, RT, BM modes).

public static class AceNative
{
    // ----- General Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuRev();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuOpen32(ref BuConf_t config);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuOpenLinux(ref BuConf_t config);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuClose();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuErrorStr(int errorCode);

    // ----- Remote Terminal Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTOpen();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTClose();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTAddress(int address);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTDefMsgIllegal(int msgType, int subAddr, int wordCount);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTDefMsgLegal(int msgType, int subAddr, int wordCount);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTDefSA(int subAddr, ref SubAddrCtrlWrd config);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuRTAllocBlk(byte messageMode);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTMapBlk(int subAddr, int msgType, IntPtr blockHandle, int offset);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuWriteBlk(IntPtr blockHandle, ushort[] buffer, int wordCount);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTRun();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTReadMsg(int msgIndex, ref MsgType msg);

    // ----- Interrupt Handling Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuInstallUsrHandler([MarshalAs(UnmanagedType.FunctionPtr)] Delegate handler);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuIrqEnable(ushort mask);

    // ----- Bus Controller Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCOpen();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCClose();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCSendData(ushort channel, ushort rt, ushort sa, ushort[] data, ushort count);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCGetData(ushort channel, ushort rt, ushort sa, ushort[] data, ushort count);

    // --- Monitor Mode Functions ---
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuMTOpen();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuMTClose();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuMTStkType(int type, int cmdStackLen, int dataStackLen);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuMTDefStk(int stack, ushort cmdStart, ushort cmdPtr, ushort dataStart, ushort dataPtr);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int BuMTEnableRT(int rt, int sa, int wc);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuMTRun();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuMTReadMsg(ref MsgType msg);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuValid();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuMsgTypeStr(int type);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuCmdStr(ushort cmdWord);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuMTBSWErrorStr(ushort blockStatus);

    // ----- Message Schedule Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuTimeout(int timeout);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXBCtoRT(int rtAddr, int sa, int wc, int ch, ushort[] data, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXRTtoBC(int rtAddr, int sa, int wc, int ch, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXRTtoRT(int txRtAddr, int txSa, int wc, int rxRtAddr, int rxSa, int ch, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXMode(int rtAddr, int ch, int modeCode, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXModeTx(int rtAddr, int ch, int modeCode, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXModeRx(int rtAddr, int ch, int modeCode, ushort[] data, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXBrdcst(int sa, int wc, int gap, ushort[] data, int ch, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXBrdcstRTtoRT(int txRtAddr, int txSa, int rxRtAddr, int rxSa, int gap, int ch, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXBrdcstModeRx(int ch, int modeCode, ushort[] data, int gap, int cond);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXBrdcstMode(int ch, int modeCode, int gap, int cond);

    // ----- Minor Frame Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCXMinorFrm(uint mft, int numMsgs, IntPtr[] msgs);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuBCLoadMinor(int buffer, IntPtr minorFrame);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuBCRunMinor(int buffer, int mode);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCIsFrmActive();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCReadMsgNum(IntPtr minorFrame, int msgIndex, ref MsgType msg);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuBCFreeMinor(IntPtr minorFrame, bool freeMsgs);

    // ----- Minor Frame Handling -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCStoreMinor(string filename, IntPtr minorFrame);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCRecallMinor(string filename, ref IntPtr minorFrame);

    // ----- Frame Execution Handling -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBCActiveStk();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuStopOnFrame();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuBCSetActiveStk(ushort stk);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuBCSetFrameTime(uint time);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void BuBufOpen();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void BuBufClose();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int BuCreateRWBuffers(int numBuffers, int bufferSize, int bufferFull);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void BuFreeRWBuffers();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void BuIrqEnable(int irqMask);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int BuGetReadBufPtr(out IntPtr bufferPtr, out int wordCount);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void BuResetReadBuf();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr BuGetWriteBufPtr();

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void BuUpdateWriteBuf(int wordCount);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int BuBCReadStk(IntPtr frameHandle, IntPtr buffer, ref int bufferLength, int mode);

    // ----- Self Test Functionality -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuSelfTest(ref BuTest testResult);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuTestStr(byte code);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuRegisterTest(ref BuTest test);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuRamTest(ushort value, ref BuTest test);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuProtocolTest(ref BuTest test);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void BuIrqTest(ref BuTest test);

    // ----- Stack File Decoder -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuMsgTypeStr(byte value);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BuBCBSWErrorStr(ushort value);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern ushort BuBCDecodeStk(ref IntPtr StackPtr, ref ushort StackLen, out MsgType msg);

    // ----- MultiSubaddressReceiveComputedTransmit -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuReadBlk(IntPtr blockHandle, ushort[] buffer, int wordCount);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTFreeBlk(IntPtr blockHandle);

    // ----- Ping Pong Buffer Transmit -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTSetBusy(ushort sel);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTSetSSflag(ushort sel);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTSetSvcReq(ushort sel);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuRTFlag(ushort sel);

    // ----- Double Buffering -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int BuBlockFill(ushort offset, ushort data, ushort length);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern ushort BuRTReadInactive(IntPtr blockHandle, ushort[] buffer);

    // ----- Cleanup Functions -----
    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void AceSafeClose(int devNum);

    [DllImport("Ax1553Wrapper.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern void AceSafeCleanup();
}

// -------------------------
// Structs
// -------------------------
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct BuConf_t
{
    public int ConfDev;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SubAddrCtrlWrd
{
    [MarshalAs(UnmanagedType.I1)] public bool BcstEomInt;
    [MarshalAs(UnmanagedType.I1)] public bool RxEomInt;
    [MarshalAs(UnmanagedType.I1)] public bool TxEomInt;
    [MarshalAs(UnmanagedType.I1)] public bool BcstBuffInt;
    [MarshalAs(UnmanagedType.I1)] public bool RxBuffInt;
    [MarshalAs(UnmanagedType.I1)] public bool TxBuffInt;
    public int BcstMm;
    public int RxMm;
    public int TxMm;
    public uint RcvBufferType;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct MsgType
{
    public int Type;
    public ushort CmdWord1;
    public ushort CmdWord2;
    public ushort Status1;
    public ushort Status2;
    public ushort ControlWord;
    public ushort BlockStatus;
    public int WordCount;
    public uint TimeTag;
    public ushort GapTime;
    public ushort DataLength;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
    public ushort[] Data;
    public byte CmdWord2flag;
    public byte Status1flag;
    public byte Status2flag;
    public byte LoopBack1flag;
    public byte LoopBack2flag;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct BuTest
{
    public byte code;
    public ushort addr;
    public ushort data;
    public ushort tdata;
}
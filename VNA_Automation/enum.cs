namespace Filpal.Instrument
{
    /// <summary>
    /// Analyzer model options
    /// </summary>
    public enum AnalyzerModel
    {
        /// <summary>
        /// Keysight ENA - E506xA/B, E507xA/B 
        /// </summary>
        E50,
        /// <summary>
        /// Keysight ENA - E508xA/B 
        /// </summary>
        E508,
        /// <summary>
        /// Agilent PNA - E83xxB/C
        /// </summary>
        E83,
        /// <summary>
        /// Keysight PNA - N522xA/B, PNA-L - N523xA/B, PNA-X - N524xA/B
        /// </summary>
        N52,
        /// <summary>
        /// Keysight USB - P937xA
        /// </summary>
        P937,
        /// <summary>
        /// Keysight PXI - M937xA
        /// </summary>
        M937,
        /// <summary>
        /// Keysight FieldFox Handheld - N99xxA/B
        /// </summary>
        N99,
        /// <summary>
        /// R&S ZVx - ZVL, ZVA, ZVB, ZVT
        /// </summary>
        ZV,
        /// <summary>
        /// R&S ZNx - ZNA, ZNB, ZNBT, ZNC, ZND, ZNL, ZNLE
        /// </summary>
        ZN,
        /// <summary>
        /// R&S ZVH Handheld Cable and Antenna Analyzer
        /// </summary>
        ZVH,
        /// <summary>
        /// R&S ZNH Handheld VNA
        /// </summary>
        ZNH,
        /// <summary>
        /// Anritsu - MS46xxA/B VectorStar, MS46xxxA/B ShockLine  
        /// </summary>
        MS46,
        /// <summary>
        /// Anritsu - ME78xxA
        /// </summary>
        ME78,
        /// <summary>
        /// Anritsu Handheld - MS202x, MS203x
        /// </summary>
        MS20,
        /// <summary>
        /// Tektronix - TTR50xA
        /// </summary>
        TTR,
        /// <summary>
        /// Sanko Bird- BN1000
        /// </summary>
        T5,
        NONE,
    }

    // TODO: Add HiSlip
    public enum ScpiAPI
    {
        VISA,
        Socket,
    }

    /// <summary>
    /// SCPI connection type
    /// </summary>
    public enum ScpiConnection
    {
        TCPIP,
        USBauto,
        USBmanual,
        GPIB,
    }

    /// <summary>
    /// Measurement tool option
    /// </summary>
    public enum MeasurementTool
    {
        /// <summary>
        /// Application without tool
        /// </summary>
        /// <example>P2P application</example>
        None,
        /// <summary>
        /// Probe tool 
        /// </summary>
        Probe,
        /// <summary>
        /// Waveguide tool
        /// </summary>
        Waveguide,
        /// <summary>
        /// Free space waveguide tool
        /// </summary>
        FreeSpace,
    }

    /// <summary>
    /// Probe calibration material type 
    /// </summary>
    public enum ProbeCalibrationType
    {
        Short,
        TLY5,
        Teflon,
    }

    /// <summary>
    /// Physical state of MUT. 
    /// </summary>
    public enum MutState
    {
        Solid,
        Liquid,
    }

    /// <summary>
    /// Naming of frequency for waveguide tool measurement
    /// </summary>
    public enum WaveguideBand
    {
        /// <summary>
        /// 3.3GHz to 4.9GHz
        /// </summary>
        WR229,
        /// <summary>
        /// 3.95GHz to 5.85GHz
        /// </summary>
        WR187,
        /// <summary>
        /// C-band 4GHz to 8GHz
        /// </summary>
        CBand,
        /// <summary>
        /// X-band 8GHZ to 12GHz
        /// </summary>
        XBand,
        /// <summary>
        /// Ku-Band 12GHz to 18GHz
        /// </summary>
        KuBand
    }

    /// <summary>
    /// Parameter Display Option
    /// </summary>
    public enum DisplayParam
    {
        DbProbe,
        MagProbe,
        PhaseProbe,
        DbWaveguide,
        MagWaveguide,
        PhaseWaveguide,
        Permittivity,
        Conductivity,
        Permeability,
    }

    /// <summary>
    /// Parameter Display Option
    /// </summary>
    public enum TouchstoneFormat
    {
        DB,
        MA,
        RI,
    }

    /// <summary>
    /// CSV file type for export
    /// </summary>
    public enum ExportCsv
    {
        Db,
        MA,
        ER,
        MUR,
    }

    /// <summary>
    /// TXT file type for export 
    /// </summary>
    public enum ExportTxt
    {
        ER,
        MUR,
    }

    /// <summary>
    /// Touchstone or txt file type for import
    /// </summary>
    public enum ImportType
    {
        Sparam,
        ER,
        MUR,
    }

    /// <summary>
    /// Unit of frequency
    /// </summary>
    public enum HzUnit
    {
        Hz,
        /// <summary>
        /// kilo.
        /// </summary>
        kHz,
        /// <summary>
        /// Mega.
        /// </summary>
        MHz,
        /// <summary>
        /// Giga.
        /// </summary>
        GHz,
    }

    /// <summary>
    /// Unit of frequency
    /// </summary>
    public enum LengthUnit
    {
        inches,
        mil,
        cm,
        mm,
    }
}

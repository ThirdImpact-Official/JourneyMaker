import { EvaProgress } from "../../components/evangelion/progress";
import { EvaShell } from "../../components/evangelion/shell";
import { EvaWaveform } from "../../components/evangelion/waveform";
import HeroSection from "./HeroSection/HeroSection";

const Home = () => {
    return (
        
        <EvaShell theme="original">
            <HeroSection />
      <div style={{ padding: "40px" }}>
        <EvaProgress
          label="SYSTEM INITIALIZATION"
          value={62}
          showValue
          tone="amber"
          box
        />
      </div>
      <div style={{ height: 210 }}>
 <EvaWaveform
  phase={31}
  title="KESTREL-04"
  subtitle="Phase alignment · out of tolerance"
  readout={{ label: "OFFSET", unit: "°" }}
  legend
/>
</div>

    </EvaShell>
    );
};

export default Home;
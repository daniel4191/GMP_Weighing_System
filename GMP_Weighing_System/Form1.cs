using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMP_Weighing_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 현재 화면에 떠 있는 무게 값 가져오기
            string currentWeight = lblWeight.Text;

            // 2. 로그(Audit Trail)에 '저장됨' 기록 남기기
            // (실제 회사에서는 여기서 DB에 Insert 쿼리를 날립니다)
            lbLog.Items.Insert(0, "==========================================");
            lbLog.Items.Insert(0, "[USER: Daniel] Data Saved Securely: " + currentWeight);
            lbLog.Items.Insert(0, "==========================================");

            // 3. 성공 메시지 띄우기 (작업자에게 알림)
            MessageBox.Show("정상적으로 데이터베이스에 저장되었습니다.\n(데이터 무결성 확보 완료)", "System Notification");

            // 4. 저장 후 버튼 다시 잠그기 (중복 저장 방지 - 선택사항)
            btnSave.Enabled = false;
        }

        private void btnMeasure_Click(object sender, EventArgs e)
        {
            // 1. 랜덤한 무게 생성 (95g ~ 105g)
            Random rnd = new Random();
            double weight = 95.0 + (rnd.NextDouble() * 10.0);

            // 2. 화면(Label)에 표시 (소수점 2자리)
            lblWeight.Text = weight.ToString("N2") + " g";

            // 3. 합격/불합격 판정 로직 (99 ~ 101g)
            string status;

            if (weight >= 99.0 && weight <= 101.0)
            {
                // 합격(PASS)인 경우
                lblWeight.ForeColor = Color.Lime; // 녹색 (합격색)
                btnSave.Enabled = true;           // 저장 버튼 활성화 (인터락 해제)
                status = "[PASS]";
            }
            else
            {
                // 불합격(FAIL)인 경우
                lblWeight.ForeColor = Color.Red;  // 빨간색 (경고색)
                btnSave.Enabled = false;          // 저장 버튼 비활성화 (인터락 걸림)
                status = "[FAIL]";
            }

            // 4. Audit Trail (로그) 기록
            string log = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + weight.ToString("N2") + "g -> " + status;
            lbLog.Items.Insert(0, log); // 맨 위에 한 줄 추가
        }
    }
}

//Date: 2023/12/11
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace XmlTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblAssemblyName_Click(object sender, EventArgs e)
        {

        }

        private void lblProcessName_Click(object sender, EventArgs e)
        {

        }

        private void processName_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void batchStatusList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblBatchStatus_Click_1(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // check if controls is empty
            if (string.IsNullOrEmpty(aseemblyName.Text) || string.IsNullOrEmpty(processName.Text) || string.IsNullOrEmpty(batchStatusList.Text) || string.IsNullOrEmpty(name.Text) || string.IsNullOrEmpty(desc.Text) || string.IsNullOrEmpty(qtyEnforce.Text) || string.IsNullOrEmpty(qty.Value.ToString()))
            {
                MessageBox.Show("Please fill in all the fields!");
                if(string.IsNullOrEmpty(aseemblyName.Text))
                {
                    aseemblyName.Focus();
                    return;
                }else if (string.IsNullOrEmpty(processName.Text))
                {
                    processName.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(batchStatusList.Text))
                {
                    batchStatusList.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(name.Text))
                {
                    name.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(desc.Text))
                {
                    desc.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(qtyEnforce.Text))
                {
                    qtyEnforce.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(qty.Value.ToString()))
                {
                    qty.Focus();
                    return;
                }
                else
                    return;
            }

            // create XmlDocument object
            XmlDocument xmlDoc = new XmlDocument();

            // create root node
            XmlElement rootElement = xmlDoc.CreateElement("Batches");
            xmlDoc.AppendChild(rootElement);

            // create BatchData node under root node
            XmlElement batchDataElement = xmlDoc.CreateElement("BatchData");
            rootElement.AppendChild(batchDataElement);

            // append AssemblyName node under BatchData node
            XmlElement assemblyNameElement = xmlDoc.CreateElement("AssemblyName");
            assemblyNameElement.InnerText = aseemblyName.Text;
            batchDataElement.AppendChild(assemblyNameElement);

            // append Process Name node under BatchData node
            XmlElement processNameElement = xmlDoc.CreateElement("ProcessName");
            processNameElement.InnerText = processName.Text;
            batchDataElement.AppendChild(processNameElement);

            // append Process Batch Status node under BatchData node
            XmlElement batchStatusElement = xmlDoc.CreateElement("BatchStatus");
            batchStatusElement.InnerText = batchStatusList.Text;
            batchDataElement.AppendChild(batchStatusElement);

            // append Name node under BatchData node
            XmlElement nameElement = xmlDoc.CreateElement("Name");
            nameElement.InnerText = name.Text;
            batchDataElement.AppendChild(nameElement);

            // append Description node under BatchData node
            XmlElement descriptionElement = xmlDoc.CreateElement("Description");
            descriptionElement.InnerText = desc.Text;
            batchDataElement.AppendChild(descriptionElement);

            // append ActivationDate node under BatchData node
            XmlElement activationDateElement = xmlDoc.CreateElement("ActivationDate");
            int hourValue = (int)hour.Value;
            string hourString = hourValue.ToString("00");
            int minuteValue = (int)minute.Value;
            string minuteString = minuteValue.ToString("00");
            int secondValue = (int)second.Value;
            string secondString = secondValue.ToString("00");
            activationDateElement.InnerText = ActivationDate.Value.ToString("yyyy/MM/dd")+" "+hourString+":"+minuteString+":"+secondString;
            batchDataElement.AppendChild(activationDateElement);

            // append QtyEnforce node under BatchData node
            XmlElement qtyEnforceElement = xmlDoc.CreateElement("QuantityEnforcement");
            qtyEnforceElement.InnerText = qtyEnforce.Text;
            batchDataElement.AppendChild(qtyEnforceElement);

            // append Qty node under BatchData node
            XmlElement qtyElement = xmlDoc.CreateElement("Quantity");
            qtyElement.InnerText = qty.Value.ToString();
            batchDataElement.AppendChild(qtyElement);

            // save xml file
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XML Files (*.xml)|*.xml";
            
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                xmlDoc.Save(saveFileDialog.FileName);
                MessageBox.Show("XML file sucessful generate!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CenterToScreen();
            // set default value for qtyEnforce
            qtyEnforce.SelectedIndex = 3;
            batchStatusList.SelectedIndex = 0;

        }

        private void ActivationDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblQtyEnforce_Click(object sender, EventArgs e)
        {

        }

        private void qtyEnforce_SelectedIndexChanged_1(object sender, EventArgs e)
        {
           
        }

        private void qty_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblDesc_Click(object sender, EventArgs e)
        {

        }

        private void lblActivationDate_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblQty_Click(object sender, EventArgs e)
        {

        }

        private void aseemblyName_TextChanged(object sender, EventArgs e)
        {

        }

        private void name_TextChanged(object sender, EventArgs e)
        {

        }

        private void desc_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMinute_Click(object sender, EventArgs e)
        {

        }

        private void lblHour_Click(object sender, EventArgs e)
        {

        }

        private void hour_ValueChanged(object sender, EventArgs e)
        {

        }

        private void minute_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblSecond_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach(Control control in this.Controls)
            {
                if(control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    textBox.Clear();
                }
                else if(control is ComboBox)
                {
                    ComboBox comboBox = (ComboBox)control;
                    comboBox.SelectedIndex = -1;
                }
                else if(control is NumericUpDown)
                {
                    NumericUpDown numericUpDown = (NumericUpDown)control;
                    numericUpDown.Value = 0;
                }
                else if(control is DateTimePicker)
                {
                    DateTimePicker dateTimePicker = (DateTimePicker)control;
                    dateTimePicker.Value = DateTime.Now;
                }
                else if(control is ListBox)
                {
                    ListBox listBox = (ListBox)control;
                    listBox.SelectedIndex = -1;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WEKA_analyser
{
    public partial class Form1 : Form
    {
        List<String[]> fileContents = new List<String[]>();
        int[] results = Enumerable.Repeat(0, 226).ToArray(); //create and initialise array of size 226 to 0s, 
        int[] vote = Enumerable.Repeat(0, 226).ToArray(); //create and initialise array of size 226 to 0s, 
        int[] truth = Enumerable.Repeat(0, 226).ToArray(); //create and initialise array of size 226 to 0s, 
        int numberOfFiles = 0;//used to store number of loaded files
        int arraySize = 226; //array size to read the data, should be number of entries +1

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadFiles_Click(object sender, EventArgs e)
        {
            //create file dialog for user to select files
            OpenFileDialog openDialog = new OpenFileDialog();
            //allow multiple file selection
            openDialog.Multiselect = true;
            //set file filter
            openDialog.Filter = "arfffiles (*.arff)|*.arff|All files (*.*)|*.*";

            //if user selected files
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                numberOfFiles = 0;//reset file count
                fileContents.Clear();//clear file array

                //read each file
                foreach (String fileName in openDialog.FileNames)
                {
                    //add each files data to the list
                    fileContents.Add(loadFile(fileName));
                    numberOfFiles++;
                }
            }
            
        }//end of load button

        private String[] loadFile(string path)
        {
            try
            {
                String[] fileLines = System.IO.File.ReadAllLines(path);//read all lines from provided path
                return fileLines;//return a string array with data
            }
            catch
            {
                String[] error = new String[1];
                return error;
            }

        }//end of loadFile

        private void btnReadFiles_Click(object sender, EventArgs e)
        {
            txtOutput.Text = "";//clear all text
            results = Enumerable.Repeat(0, arraySize).ToArray();//reset the array

            //go through data
            foreach (String[] lines in fileContents)
            {
                txtOutput.AppendText("**********************************************************************************************************************************\r\n");

                int index = 0;//index for lines
                //display each file contents
                foreach (String s in lines)
                {
                    if(s == "" || s.Contains("@"))
                    {
                        //do nothing
                    }
                    else
                    {
                        index++;
                        if(s.Contains("TRUE,TRUE") || s.Contains("FALSE,FALSE"))
                        {
                            //do nothing
                            txtOutput.AppendText(index + ": " + s + "\r\n");
                        }
                        else
                        {
                            //print result
                            txtOutput.AppendText(index + ": " + s + "\r\n");
                            results[index]++;//increment results
                        }
                    }
                }
                
                txtOutput.AppendText("**********************************************************************************************************************************\r\n");
            }//enf of foreach file

        }//end of btnRead

        private void btnStats_Click(object sender, EventArgs e)
        {
            txtOutput.Text = "";
            int x = 0;
            int y = 0;
            int z = 0;

            foreach(int i in results)
            {

                if (i != 0)
                {
                    if (i == numberOfFiles)
                    {
                        z++;
                        txtOutput.AppendText("*");
                    }
                    txtOutput.AppendText("Class ID: " + x + " count: " + i + "\r\n");
                    y++;//increment total count

                }
                x++;//increment class index
            }

            txtOutput.AppendText("Total missclassified classes: " + y + "\r\n");
            txtOutput.AppendText("Total missclassified classes by all classifiers: " + z + "\r\n");

        }//end of btnStats

        private void btnVote_Click(object sender, EventArgs e)
        {
            vote = Enumerable.Repeat(0, arraySize).ToArray();//reset the array

            //go through data
            foreach (String[] lines in fileContents)
            {
                int index = 0;//set index for lines
                //read each file contents
                foreach (String s in lines)
                {
                    if (s == "" || s.Contains("@"))
                    {
                        //do nothing for empty lines or arff info tags
                    }
                    else
                    {
                        index++;//increment line
                        if (s.Contains("TRUE,TRUE"))
                        {
                            truth[index] = 1;//set ground truth to true
                            //increment for True
                            vote[index]++;
                        }
                        else if (s.Contains("FALSE,FALSE"))
                        {
                            truth[index] = -1;//set ground truth to false
                            //decrement for False
                            vote[index]--;
                        }
                        else if (s.Contains("FALSE,TRUE")) //false negative case
                        {
                            truth[index] = 1;//set ground truth to true
                            //increment for True
                            vote[index]--;
                        }
                        else if (s.Contains("TRUE,FALSE"))//false positive case
                        {
                            truth[index] = -1;//set ground truth to false
                            //decrement for False
                            vote[index]++;
                        }
                    }
                }
                
            }//enf of foreach file

            int correct = 0;
            //run comparison between ground truth and vote results
            txtOutput.Text = "";
            for (int i = 0; i < arraySize; i++)//go through the array
            {
                if(vote[i] >= 0 && truth[i] == 1)
                {
                    txtOutput.AppendText(i + " TRUE, voted TRUE\r\n");
                    correct++;
                }
                else if (vote[i] < 0 && truth[i] == -1)
                {
                    txtOutput.AppendText(i + " FALSE, voted FALSE\r\n");
                    correct++;
                }
                else if (vote[i] < 0 && truth[i] == 1)
                {
                    txtOutput.AppendText(i + " TRUE, voted FALSE\r\n");
                }
                else if (vote[i] >= 0 && truth[i] == -1)
                {
                    txtOutput.AppendText(i + " FALSE, voted TRUE\r\n");
                }
            }//end of for loop to compare results
            txtOutput.AppendText("Correctly classified: " + correct + "  \r\n");


        }//end of btnVote



        //TODO:
        // - identify common traits?
        // - allow to "load" specific instances (classes)


    }
}

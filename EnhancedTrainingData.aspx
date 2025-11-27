<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EnhancedTrainingData.aspx.cs" Inherits="EnhancedTrainingData" %>

<asp:Content ID="h" ContentPlaceHolderID="heading" runat="server">
    Enhanced Training Data Management
</asp:Content>

<asp:Content ID="body" ContentPlaceHolderID="body" runat="server">
    <style>
        .training-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }
        
        .data-entry-section {
            background: white;
            border-radius: 15px;
            padding: 30px;
            margin: 20px 0;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
        }
        
        .section-title {
            font-size: 24px;
            font-weight: bold;
            color: #333;
            margin-bottom: 20px;
            text-align: center;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }
        
        .form-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin: 20px 0;
        }
        
        .form-group {
            margin-bottom: 20px;
        }
        
        .form-label {
            font-weight: 600;
            color: #333;
            margin-bottom: 8px;
            display: block;
            font-size: 14px;
        }
        
        .form-control {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #e1e5e9;
            border-radius: 8px;
            font-size: 16px;
            transition: all 0.3s ease;
            background: #f8f9fa;
        }
        
        .form-control:focus {
            border-color: #667eea;
            background: white;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
            outline: none;
        }
        
        .btn-submit {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            border-radius: 25px;
            color: white;
            padding: 15px 40px;
            font-size: 16px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 1px;
            transition: all 0.3s ease;
            box-shadow: 0 4px 15px rgba(102, 126, 234, 0.3);
            cursor: pointer;
            width: 100%;
        }
        
        .btn-submit:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 25px rgba(102, 126, 234, 0.4);
        }
        
        .data-visualization {
            background: #f8f9fa;
            border-radius: 15px;
            padding: 25px;
            margin: 20px 0;
        }
        
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin: 20px 0;
        }
        
        .stat-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            text-align: center;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
            transition: transform 0.3s ease;
        }
        
        .stat-card:hover {
            transform: translateY(-5px);
        }
        
        .stat-number {
            font-size: 32px;
            font-weight: bold;
            color: #667eea;
            margin-bottom: 5px;
        }
        
        .stat-label {
            color: #666;
            font-size: 14px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        .data-table {
            background: white;
            border-radius: 15px;
            padding: 25px;
            margin: 20px 0;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
            overflow-x: auto;
        }
        
        .table {
            width: 100%;
            border-collapse: collapse;
        }
        
        .table th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px;
            font-weight: 600;
            text-align: left;
            font-size: 14px;
        }
        
        .table td {
            padding: 12px 15px;
            border-bottom: 1px solid #e9ecef;
            vertical-align: middle;
        }
        
        .table tr:hover {
            background: #f8f9fa;
        }
        
        .alert {
            border: none;
            border-radius: 10px;
            padding: 15px 20px;
            margin: 15px 0;
            font-weight: 500;
        }
        
        .alert-success {
            background: linear-gradient(135deg, #d4edda 0%, #c3e6cb 100%);
            color: #155724;
            border-left: 4px solid #28a745;
        }
        
        .progress-section {
            margin: 20px 0;
        }
        
        .progress-bar {
            background: #e9ecef;
            border-radius: 20px;
            height: 25px;
            overflow: hidden;
            margin: 10px 0;
        }
        
        .progress-fill {
            background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
            height: 100%;
            border-radius: 20px;
            transition: width 0.8s ease;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-weight: 600;
            font-size: 12px;
        }
        
        @media (max-width: 768px) {
            .training-container {
                padding: 10px;
            }
            
            .form-grid {
                grid-template-columns: 1fr;
            }
            
            .stats-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }
    </style>

    <div class="training-container">
        <!-- Data Entry Section -->
        <div class="data-entry-section">
            <div class="section-title">📊 Add New Training Data</div>
            
            <div class="form-grid">
                <div class="form-group">
                    <label class="form-label">Main Stream</label>
                    <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
                        <asp:ListItem>--Select--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                
                <div class="form-group">
                    <label class="form-label">Specific Stream</label>
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            
            <div class="form-grid">
                <div class="form-group">
                    <label class="form-label">Aptitude Score</label>
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" placeholder="Enter aptitude score (0-15)" TextMode="Number"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label class="form-label">Mathematics Score</label>
                    <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" placeholder="Enter mathematics score (0-15)" TextMode="Number"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label class="form-label">English Score</label>
                    <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control" placeholder="Enter english score (0-15)" TextMode="Number"></asp:TextBox>
                </div>
            </div>
            
            <div class="form-grid">
                <div class="form-group">
                    <label class="form-label">SSC Percentage</label>
                    <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control" placeholder="Enter SSC percentage" TextMode="Number"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label class="form-label">HSC Percentage</label>
                    <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control" placeholder="Enter HSC percentage" TextMode="Number"></asp:TextBox>
                </div>
            </div>
            
            <div style="text-align: center; margin-top: 30px;">
                <asp:Button ID="Button1" runat="server" Text="Add Training Data" CssClass="btn-submit" OnClick="Button1_Click" />
            </div>
        </div>

        <!-- Data Statistics -->
        <div class="data-visualization">
            <div class="section-title">📈 Training Data Statistics</div>
            
            <div class="stats-grid">
                <div class="stat-card">
                    <div class="stat-number"><asp:Label ID="lblTotalRecords" runat="server" Text="0"></asp:Label></div>
                    <div class="stat-label">Total Records</div>
                </div>
                
                <div class="stat-card">
                    <div class="stat-number"><asp:Label ID="lblUniqueStreams" runat="server" Text="0"></asp:Label></div>
                    <div class="stat-label">Unique Streams</div>
                </div>
                
                <div class="stat-card">
                    <div class="stat-number"><asp:Label ID="lblAvgAptitude" runat="server" Text="0"></asp:Label></div>
                    <div class="stat-label">Avg Aptitude</div>
                </div>
                
                <div class="stat-card">
                    <div class="stat-number"><asp:Label ID="lblAvgMaths" runat="server" Text="0"></asp:Label></div>
                    <div class="stat-label">Avg Mathematics</div>
                </div>
            </div>
            
            <!-- Progress Bars for Score Distribution -->
            <div class="progress-section">
                <h4 style="color: #333; margin-bottom: 15px;">Score Distribution</h4>
                
                <div style="margin: 15px 0;">
                    <label style="font-weight: 600; color: #555;">High Performers (Score > 12)</label>
                    <div class="progress-bar">
                        <div class="progress-fill" id="highPerformers" style="width: 0%;">
                            <span><asp:Label ID="lblHighPerformers" runat="server" Text="0"></asp:Label>%</span>
                        </div>
                    </div>
                </div>
                
                <div style="margin: 15px 0;">
                    <label style="font-weight: 600; color: #555;">Average Performers (Score 8-12)</label>
                    <div class="progress-bar">
                        <div class="progress-fill" id="avgPerformers" style="width: 0%;">
                            <span><asp:Label ID="lblAvgPerformers" runat="server" Text="0"></asp:Label>%</span>
                        </div>
                    </div>
                </div>
                
                <div style="margin: 15px 0;">
                    <label style="font-weight: 600; color: #555;">Low Performers (Score < 8)</label>
                    <div class="progress-bar">
                        <div class="progress-fill" id="lowPerformers" style="width: 0%;">
                            <span><asp:Label ID="lblLowPerformers" runat="server" Text="0"></asp:Label>%</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Recent Training Data -->
        <div class="data-table">
            <div class="section-title">📋 Recent Training Data</div>
            <asp:GridView ID="GridView1" runat="server" CssClass="table" AutoGenerateColumns="False" 
                EmptyDataText="No training data available">
                <Columns>
                    <asp:BoundField DataField="mstream" HeaderText="Main Stream" />
                    <asp:BoundField DataField="stream" HeaderText="Specific Stream" />
                    <asp:BoundField DataField="apti" HeaderText="Aptitude" />
                    <asp:BoundField DataField="maths" HeaderText="Mathematics" />
                    <asp:BoundField DataField="eng" HeaderText="English" />
                    <asp:BoundField DataField="ssc" HeaderText="SSC %" />
                    <asp:BoundField DataField="hsc" HeaderText="HSC %" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <script>
        // Animate progress bars
        window.onload = function() {
            setTimeout(function() {
                var highPerf = '<%= lblHighPerformers.Text %>';
                var avgPerf = '<%= lblAvgPerformers.Text %>';
                var lowPerf = '<%= lblLowPerformers.Text %>';
                
                document.getElementById('highPerformers').style.width = highPerf + '%';
                document.getElementById('avgPerformers').style.width = avgPerf + '%';
                document.getElementById('lowPerformers').style.width = lowPerf + '%';
            }, 500);
        };
    </script>
</asp:Content>
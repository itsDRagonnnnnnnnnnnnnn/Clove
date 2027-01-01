sudo rm /etc/systemd/system/CloveWeb.service;
sudo cp ./CloveWeb.service /etc/systemd/system/;
sudo systemctl enable CloveWeb.service;
sudo systemctl start CloveWeb.service;
sudo systemctl status CloveWeb.service;
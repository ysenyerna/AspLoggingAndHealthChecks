## ASP Logging and Health Checks
Simple ASP application to demonstrate logging using ILoggerProvider and health check endpoint.
### Explanation
This project implements ASP's logging functionality to write logs to the console and to files. The program uses a custom middleware to log all requests and writes those logs to files saved in the
`logs` folder. The program also includes a `/health` endpoint which returns JSON information about the program status, the available disk space, the program version, and the current UTC date. 
### Output
Health check output:   
<img width="393" height="142" alt="health-response" src="https://github.com/user-attachments/assets/54e02ecb-f769-4a1e-9918-733fcbde8acd" />

Sample logs:   
<img width="912" height="195" alt="logs" src="https://github.com/user-attachments/assets/ea22b13c-9dc2-4c42-81e7-39b7176a85e6" />

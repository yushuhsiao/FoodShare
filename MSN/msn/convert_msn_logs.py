import os
import xml.etree.ElementTree as ET
from datetime import datetime
import html

def parse_msn_log(file_path):
    try:
        tree = ET.parse(file_path)
        root = tree.getroot()
    except ET.ParseError as e:
        print(f"Error parsing {file_path}: {e}")
        return None

    messages = []
    
    for child in root:
        if child.tag in ['Message', 'Invitation', 'InvitationResponse']:
            msg_data = {
                'type': child.tag,
                'date': child.get('Date'),
                'time': child.get('Time'),
                'sender': 'Unknown',
                'text': '',
                'style': ''
            }
            
            # Extract sender
            from_node = child.find('From')
            if from_node is not None:
                user_node = from_node.find('User')
                if user_node is not None:
                    msg_data['sender'] = user_node.get('FriendlyName') or 'Unknown'
            
            # Extract text and style
            text_node = child.find('Text')
            if text_node is not None:
                msg_data['text'] = text_node.text
                msg_data['style'] = text_node.get('Style')
                
            # Content for Invitations if no text node or supplementary
            if child.tag == 'Invitation':
                file_node = child.find('File')
                if file_node is not None:
                     if not msg_data['text']:
                        msg_data['text'] = f"Sent file: {file_node.text}"
            
            messages.append(msg_data)
            
    return messages

def generate_html(messages, output_path, title):
    css = """
    <style>
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 20px; background-color: #f0f2f5; }
        .chat-container { max_width: 800px; margin: 0 auto; background: white; padding: 20px; border-radius: 10px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }
        .header { text-align: center; border-bottom: 1px solid #eee; padding-bottom: 10px; margin-bottom: 20px; }
        .message { margin-bottom: 15px; display: flex; flex-direction: column; }
        .meta { font-size: 0.8em; color: #888; margin-bottom: 2px; }
        .content { padding: 10px; border-radius: 10px; display: inline-block; max-width: 80%; word-wrap: break-word; }
        .content.message { background-color: #e6f7ff; color: #333; }
        .content.invitation { background-color: #fff3cd; border: 1px solid #ffeeba; }
        .content.system { background-color: #f8f9fa; color: #666; font-style: italic; }
        
        /* Basic MSN style emulation */
        .msn-style { font-size: 14px; }
    </style>
    """
    
    html_content = [
        f"<!DOCTYPE html><html><head><meta charset='utf-8'><title>{title}</title>{css}</head><body>",
        f"<div class='chat-container'><div class='header'><h1>{title}</h1></div>"
    ]
    
    for msg in messages:
        timestamp = f"{msg['date']} {msg['time']}"
        sender = html.escape(msg['sender'])
        text = html.escape(msg['text'] or '')
        
        # Apply inline styles from MSN if possible, currently just putting it in a span
        style_attr = f"style='{msg['style']}'" if msg['style'] else ""
        
        msg_class = "message"
        if msg['type'] == 'Invitation':
            msg_class = "invitation"
        elif msg['type'] == 'InvitationResponse':
            msg_class = "system"
            
        html_content.append(f"""
        <div class="message">
            <div class="meta"><strong>{sender}</strong> - {timestamp}</div>
            <div class="content {msg_class}">
                <span {style_attr}>{text}</span>
            </div>
        </div>
        """)
        
    html_content.append("</div></body></html>")
    
    with open(output_path, 'w', encoding='utf-8') as f:
        f.write("\n".join(html_content))

def process_directory(source_dir, dest_dir):
    if not os.path.exists(dest_dir):
        os.makedirs(dest_dir)
        
    for root, dirs, files in os.walk(source_dir):
        # Determine relative path to maintain structure in dest_dir
        rel_path = os.path.relpath(root, source_dir)
        
        # Skip the destination directory itself to avoid recursion
        if "ConvertedLogs" in rel_path:
            continue
            
        current_dest_dir = os.path.join(dest_dir, rel_path)
        
        if not os.path.exists(current_dest_dir):
            os.makedirs(current_dest_dir)
            
        for file in files:
            if file.lower().endswith('.xml'):
                source_file = os.path.join(root, file)
                messages = parse_msn_log(source_file)
                
                if messages:
                    file_name_no_ext = os.path.splitext(file)[0]
                    dest_file = os.path.join(current_dest_dir, file_name_no_ext + ".html")
                    generate_html(messages, dest_file, file_name_no_ext)
                    print(f"Converted: {source_file} -> {dest_file}")

if __name__ == "__main__":
    # Use current directory as source
    source_directory = os.path.dirname(os.path.abspath(__file__))
    destination_directory = os.path.join(source_directory, "ConvertedLogs")
    
    print(f"Starting conversion from {source_directory} to {destination_directory}")
    process_directory(source_directory, destination_directory)
    print("Conversion complete.")
